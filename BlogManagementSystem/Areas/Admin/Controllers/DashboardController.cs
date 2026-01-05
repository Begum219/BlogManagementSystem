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
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Index()
        {
            var dashboardData = new
            {
                TotalPosts = await _context.Posts.CountAsync(),
                TotalUsers = await _context.Users.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                TotalTags = await _context.Tags.CountAsync(),
                PublishedPosts = await _context.Posts.Where(p => p.IsPublished).CountAsync(),
                DraftPosts = await _context.Posts.Where(p => !p.IsPublished).CountAsync(),
                TotalComments = await _context.Comments.CountAsync(),
                ApprovedComments = await _context.Comments.Where(c => c.IsApproved).CountAsync()
            };
            return View(dashboardData);
        }

        // GET: Admin/Dashboard/Comments
        public async Task<IActionResult> Comments()
        {
            var comments = await _context.Comments
                .Include(c => c.Post)
                .Include(c => c.User)
                .Where(c => c.ParentCommentId == null)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return View(comments);
        }

        // GET: Admin/Dashboard/Reply/5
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

        // POST: Admin/Dashboard/Reply/5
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
            return RedirectToAction("Comments");
        }

        // POST: Admin/Dashboard/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int? id)
        {
            if (id == null)
                return NotFound();

            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
                return NotFound();

            comment.IsApproved = true;
            _context.Update(comment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Yorum onaylandı!";
            return RedirectToAction("Comments");
        }

        // POST: Admin/Dashboard/DeleteComment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int? id)
        {
            if (id == null)
                return NotFound();

            var comment = await _context.Comments
                .Include(c => c.Replies)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound();

            var replies = await _context.Comments
                .Where(c => c.ParentCommentId == id)
                .ToListAsync();

            _context.Comments.RemoveRange(replies);
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Yorum silindi!";
            return RedirectToAction("Comments");
        }
    }
}