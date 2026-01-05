using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BlogManagementSystem.Data;
using BlogManagementSystem.Models.Domain;
using System.Security.Claims;

namespace BlogManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Comments
        // GET: Admin/Comments
        // GET: Admin/Comments
        public async Task<IActionResult> Index()
        {
            var comments = await _context.Comments
                .Include(c => c.Post)
                .Include(c => c.User)
                .Include(c => c.Replies)
                .Where(c => c.IsApproved)  // ← SADECE ONAYLILARI GÖSTER
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return View(comments);
        }
        // GET: Admin/Comments/Pending
        // GET: Admin/Comments/Pending
        public async Task<IActionResult> Pending()
        {
            var pendingComments = await _context.Comments
                .Where(c => !c.IsApproved)  // ← Tüm reply'leri de içerir (ParentCommentId null olsun ya da olmasın)
                .Include(c => c.User)
                .Include(c => c.Post)
                .Include(c => c.ParentComment)  // ← Eğer reply ise, ana yorumu göster
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return View(pendingComments);
        }

        // GET: Admin/Comments/Reply/5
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

            return View(comment);
        }

        // POST: Admin/Comments/Reply/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int id, string replyContent)
        {
            if (string.IsNullOrWhiteSpace(replyContent))
            {
                TempData["Error"] = "Cevap boş bırakılamaz!";
                return RedirectToAction("Reply", new { id });
            }

            var parentComment = await _context.Comments.FindAsync(id);
            if (parentComment == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var reply = new Comment
            {
                Content = replyContent,
                PostId = parentComment.PostId,
                UserId = userId,
                ParentCommentId = id,
                IsApproved = true,
                CreatedDate = DateTime.Now
            };

            _context.Comments.Add(reply);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cevap başarıyla eklendi!";
            return RedirectToAction("Index");
        }

        // POST: Admin/Comments/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
                return NotFound();

            comment.IsApproved = true;
            _context.Update(comment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Yorum onaylandı!";
            return RedirectToAction(nameof(Pending));
        }

        // POST: Admin/Comments/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.Replies)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound();

            // Reply'leri de sil
            var replies = await _context.Comments
                .Where(c => c.ParentCommentId == id)
                .ToListAsync();

            _context.Comments.RemoveRange(replies);
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Yorum reddedildi!";
            return RedirectToAction(nameof(Pending));
        }
        // POST: Admin/Comments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.Replies)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound();

            try
            {
                // ÖNCE reply'leri sil
                var replies = await _context.Comments
                    .Where(c => c.ParentCommentId == id)
                    .ToListAsync();

                if (replies.Any())
                {
                    _context.Comments.RemoveRange(replies);
                    await _context.SaveChangesAsync();
                }

                // SONRA ana yorumu sil
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Yorum ve cevapları silindi!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Yorum silinirken hata oluştu!";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}