using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BlogManagementSystem.Data;
using BlogManagementSystem.Models.Domain;
using System.Security.Claims;

namespace BlogManagementSystem.Areas.Writer.Controllers
{
    [Area("Writer")]
    [Authorize(Roles = "Writer,Admin")]
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Writer/Comments
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("Admin");

            IQueryable<Comment> commentsQuery = _context.Comments
                .Include(c => c.Post)
                .Include(c => c.User)
                .Where(c => c.ParentCommentId == null);

            // Yazar sadece kendi yazılarında gelen yorumları görsün
            if (!isAdmin)
            {
                commentsQuery = commentsQuery.Where(c => c.Post.WriterId == userId);
            }

            var comments = await commentsQuery
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return View(comments);
        }

        // GET: Writer/Comments/Reply/5
        public async Task<IActionResult> Reply(int? id)
        {
            if (id == null)
                return NotFound();

            var comment = await _context.Comments
                .Include(c => c.Post)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound();

            // Yazar sadece kendi yazısında gelen yoruma cevap verebilir
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && comment.Post.WriterId != userId)
                return Forbid();

            return View(comment);
        }

        // POST: Writer/Comments/Reply/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int id, string replyContent)
        {
            if (string.IsNullOrWhiteSpace(replyContent))
            {
                TempData["Error"] = "Cevap boş bırakılamaz!";
                return RedirectToAction("Reply", new { id });
            }

            var parentComment = await _context.Comments
                .Include(c => c.Post)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (parentComment == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Yazar sadece kendi yazısında cevap verebilir
            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && parentComment.Post.WriterId != userId)
                return Forbid();

            var reply = new Comment
            {
                Content = replyContent,
                PostId = parentComment.PostId,
                UserId = userId,
                ParentCommentId = id,
                IsApproved = false,
                CreatedDate = DateTime.Now
            };

            _context.Comments.Add(reply);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cevap gönderildi! Onaylandıktan sonra görünecektir.";
            return RedirectToAction("Index");
        }

        // POST: Writer/Comments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.Post)
                .Include(c => c.Replies)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole("Admin");

            // Yazar sadece kendi yazısının yorumlarını silebilir
            if (!isAdmin && comment.Post.WriterId != userId)
                return Forbid();

            try
            {
                // Reply'leri sil
                var replies = await _context.Comments
                    .Where(c => c.ParentCommentId == id)
                    .ToListAsync();

                if (replies.Any())
                {
                    _context.Comments.RemoveRange(replies);
                    await _context.SaveChangesAsync();
                }

                // Ana yorumu sil
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Yorum silindi!";
                return RedirectToAction("Index");
            }
            catch
            {
                TempData["Error"] = "Silme işlemi sırasında hata oluştu!";
                return RedirectToAction("Index");
            }
        }
    }
}