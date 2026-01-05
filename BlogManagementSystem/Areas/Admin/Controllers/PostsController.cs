using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BlogManagementSystem.Data;
using BlogManagementSystem.Models.Domain;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BlogManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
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
                .FirstOrDefaultAsync(m => m.Id == id);

            if (post == null)
                return NotFound();

            return View(post);
        }

        // GET: Posts/Create
        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            ViewData["Tags"] = await _context.Tags.ToListAsync();
            return View();
        }

        // POST: Posts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Summary,Content,FeaturedImage,CategoryId,IsPublished")] Post post, int[]? selectedTags)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            post.WriterId = userId;

            if (post.CategoryId <= 0)
            {
                ModelState.AddModelError("CategoryId", "Lütfen bir kategori seçiniz");
            }

            ModelState.Remove("WriterId");
            ModelState.Remove("Writer");
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                post.CreatedDate = DateTime.Now;
                _context.Add(post);
                await _context.SaveChangesAsync();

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

        // GET: Posts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var post = await _context.Posts
                .Include(p => p.PostTags)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (post == null)
                return NotFound();

            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", post.CategoryId);
            ViewData["Tags"] = await _context.Tags.ToListAsync();
            ViewData["SelectedTags"] = post.PostTags.Select(pt => pt.TagId).ToList();

            return View(post);
        }

        // POST: Posts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Summary,Content,FeaturedImage,CategoryId,IsPublished")] Post post, int[]? selectedTags)
        {
            if (id != post.Id)
                return NotFound();

            var existingPost = await _context.Posts
                .Include(p => p.PostTags)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (existingPost == null)
                return NotFound();

            if (post.CategoryId <= 0)
            {
                ModelState.AddModelError("CategoryId", "Lütfen bir kategori seçiniz");
            }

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
            ViewData["SelectedTags"] = existingPost.PostTags.Select(pt => pt.TagId).ToList();
            return View(post);
        }

        // GET: Posts/Delete/5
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

            return View(post);
        }

        // POST: Posts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post != null)
            {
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