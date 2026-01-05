using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BlogManagementSystem.Data;
using BlogManagementSystem.Models.Domain;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BlogManagementSystem.Controllers
{
    public class PostsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PostsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Posts
        public async Task<IActionResult> Index(int pageNumber = 1)
        {
            const int pageSize = 10; // Her sayfada 10 yazı

            if (pageNumber < 1)
                pageNumber = 1;

            var postsQuery = _context.Posts
                .Include(p => p.Category)
                .Include(p => p.Writer)
                .Include(p => p.PostTags)
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.CreatedDate);

            // Toplam yazı sayısı
            int totalPosts = await postsQuery.CountAsync();

            // Sayfa hesapla
            int totalPages = (int)Math.Ceiling(totalPosts / (double)pageSize);

            if (pageNumber > totalPages && totalPages > 0)
                pageNumber = totalPages;

            // Skip ve Take ile pagination
            var posts = await postsQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // View'e aktarıldığı veriler
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalPosts = totalPosts;

            return View(posts);
        }

        // GET: Posts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var post = await _context.Posts
                .Include(p => p.Category)
                .Include(p => p.Writer)
                .Include(p => p.PostTags)
                .ThenInclude(pt => pt.Tag)
                .Include(p => p.Comments.Where(c => c.IsApproved))
                .ThenInclude(c => c.Replies)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (post == null)
                return NotFound();

            // Görüntüleme sayısını artır
            post.ViewCount++;
            _context.Update(post);
            await _context.SaveChangesAsync();

            return View(post);
        }

        // GET: Posts/Create
        [Authorize(Roles = "Writer,Admin")]
        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            ViewData["Tags"] = await _context.Tags.ToListAsync();
            return View();
        }

        // POST: Posts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Writer,Admin")]
        public async Task<IActionResult> Create([Bind("Title,Summary,Content,FeaturedImage,CategoryId,IsPublished")] Post post, int[]? selectedTags)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            post.WriterId = userId;

            // Kategori zorunlu kontrolü
            if (post.CategoryId <= 0)
            {
                ModelState.AddModelError("CategoryId", "Lütfen bir kategori seçiniz");
            }

            // WriterId ve Writer hatalarını kaldır (biz controller'da atıyoruz)
            ModelState.Remove("WriterId");
            ModelState.Remove("Writer");
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                post.CreatedDate = DateTime.Now;
                _context.Add(post);
                await _context.SaveChangesAsync();

                // Tag'leri ekle
                if (selectedTags != null && selectedTags.Length > 0)
                {
                    foreach (var tagId in selectedTags)
                    {
                        var postTag = new PostTag { PostId = post.Id, TagId = tagId };
                        _context.PostTags.Add(postTag);
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", post.CategoryId);
            ViewData["Tags"] = await _context.Tags.ToListAsync();
            return View(post);
        }

        // POST: Posts/AddComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AddComment(int postId, [Bind("Content")] Comment comment)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // BAN KONTROLÜ
            if (!string.IsNullOrEmpty(userId))
            {
                var bannedUser = await _context.BannedUsers
                    .FirstOrDefaultAsync(b => b.UserId == userId && b.BannedUntil > DateTime.Now);

                if (bannedUser != null)
                {
                    TempData["Error"] = $"Bu hesap {bannedUser.BannedUntil.Value.ToString("dd/MM/yyyy")} tarihine kadar banlanmıştır!";
                    return RedirectToAction("Details", new { id = postId });
                }
            }

            // Zorunlu field hatalarını kaldır (biz controller'da atıyoruz)
            ModelState.Remove("Post");
            ModelState.Remove("User");
            ModelState.Remove("PostId");
            ModelState.Remove("UserId");
            ModelState.Remove("CreatedDate");

            // Boş yorum kontrolü
            if (string.IsNullOrWhiteSpace(comment.Content))
            {
                TempData["Error"] = "Yorum boş bırakılamaz!";
                return RedirectToAction("Details", new { id = postId });
            }

            // Model validation kontrolü
            if (!ModelState.IsValid)
            {
                var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)));
                TempData["Error"] = $"Lütfen geçerli bir yorum yazın! {errors}";
                return RedirectToAction("Details", new { id = postId });
            }

            var post = await _context.Posts.FindAsync(postId);
            if (post == null)
                return NotFound();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            comment.PostId = postId;
            comment.UserId = userId;
            comment.CreatedDate = DateTime.Now;
            comment.IsApproved = false;

            _context.Add(comment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Yorumunuz başarıyla eklendi. Onaylandıktan sonra görünecektir.";
            return RedirectToAction("Details", new { id = postId });
        }

        // POST: Posts/AddReply/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReply(int id, int postId, string Content)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // BAN KONTROLÜ
            if (!string.IsNullOrEmpty(userId))
            {
                var bannedUser = await _context.BannedUsers
                    .FirstOrDefaultAsync(b => b.UserId == userId && b.BannedUntil > DateTime.Now);

                if (bannedUser != null)
                {
                    TempData["Error"] = $"Bu hesap {bannedUser.BannedUntil.Value.ToString("dd/MM/yyyy")} tarihine kadar banlanmıştır!";
                    return RedirectToAction("Details", new { id = postId });
                }
            }

            if (string.IsNullOrWhiteSpace(Content))
            {
                TempData["Error"] = "Cevap boş bırakılamaz!";
                return RedirectToAction("Details", new { id = postId });
            }

            var parentComment = await _context.Comments.FindAsync(id);
            if (parentComment == null)
                return NotFound();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var reply = new Comment
            {
                Content = Content,
                PostId = postId,
                UserId = userId,
                ParentCommentId = id,
                IsApproved = false,
                CreatedDate = DateTime.Now
            };

            _context.Comments.Add(reply);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cevap gönderildi! Onaylandıktan sonra görünecektir.";
            return RedirectToAction("Details", new { id = postId });
        }

        // GET: Posts/Edit/5
        [Authorize(Roles = "Writer,Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var post = await _context.Posts
                .Include(p => p.PostTags)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (post == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            // Yazar sadece kendi yazılarını düzenleyebilir
            if (post.WriterId != userId && !isAdmin)
                return Forbid();

            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", post.CategoryId);
            ViewData["Tags"] = await _context.Tags.ToListAsync();
            ViewData["SelectedTags"] = post.PostTags.Select(pt => pt.TagId).ToList();

            return View(post);
        }

        // POST: Posts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Writer,Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Summary,Content,FeaturedImage,CategoryId,IsPublished")] Post post, int[]? selectedTags)
        {
            if (id != post.Id)
                return NotFound();

            var existingPost = await _context.Posts
                .Include(p => p.PostTags)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (existingPost == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            if (existingPost.WriterId != userId && !isAdmin)
                return Forbid();

            // Kategori zorunlu kontrolü
            if (post.CategoryId <= 0)
            {
                ModelState.AddModelError("CategoryId", "Lütfen bir kategori seçiniz");
            }

            // WriterId ve Writer hatalarını kaldır (biz controller'da atıyoruz)
            ModelState.Remove("WriterId");
            ModelState.Remove("Writer");
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                try
                {
                    existingPost.Title = post.Title;
                    existingPost.Content = post.Content;
                    existingPost.Summary = post.Summary;
                    existingPost.FeaturedImage = post.FeaturedImage;
                    existingPost.CategoryId = post.CategoryId;
                    existingPost.IsPublished = post.IsPublished;
                    existingPost.UpdatedDate = DateTime.Now;

                    // Tag'leri güncelle
                    existingPost.PostTags.Clear();
                    if (selectedTags != null && selectedTags.Length > 0)
                    {
                        foreach (var tagId in selectedTags)
                        {
                            var postTag = new PostTag { PostId = existingPost.Id, TagId = tagId };
                            existingPost.PostTags.Add(postTag);
                        }
                    }

                    _context.Update(existingPost);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PostExists(post.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", post.CategoryId);
            ViewData["Tags"] = await _context.Tags.ToListAsync();
            ViewData["SelectedTags"] = post.PostTags.Select(pt => pt.TagId).ToList();
            return View(post);
        }

        // GET: Posts/Delete/5
        [Authorize(Roles = "Writer,Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var post = await _context.Posts
                .Include(p => p.Category)
                .Include(p => p.Writer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (post == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            if (post.WriterId != userId && !isAdmin)
                return Forbid();

            return View(post);
        }

        // POST: Posts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Writer,Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post != null)
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var isAdmin = User.IsInRole("Admin");

                if (post.WriterId != userId && !isAdmin)
                    return Forbid();

                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PostExists(int id)
        {
            return _context.Posts.Any(e => e.Id == id);
        }
    }
}