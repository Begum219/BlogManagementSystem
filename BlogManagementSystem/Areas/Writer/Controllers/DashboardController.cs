using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BlogManagementSystem.Data;
using System.Security.Claims;

namespace BlogManagementSystem.Areas.Writer.Controllers
{
    [Area("Writer")]
    [Authorize(Roles = "Writer,Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Writer/Dashboard
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            // Admin tüm yazıları görebilir, Writer sadece kendi yazılarını
            var userPosts = await _context.Posts
                .Where(p => isAdmin || p.WriterId == userId)
                .Include(p => p.Category)
                .Include(p => p.PostTags)
                .ToListAsync();

            // Yorumları çekmek için Writer'ın yazılarına gelen yorumlar
            var writerPostIds = userPosts.Select(p => p.Id).ToList();

            var totalComments = await _context.Comments
                .Where(c => writerPostIds.Contains(c.PostId))
                .CountAsync();

            var approvedComments = await _context.Comments
                .Where(c => writerPostIds.Contains(c.PostId) && c.IsApproved)
                .CountAsync();

            var dashboardData = new
            {
                TotalPosts = userPosts.Count,
                PublishedPosts = userPosts.Where(p => p.IsPublished).Count(),
                DraftPosts = userPosts.Where(p => !p.IsPublished).Count(),
                TotalViews = userPosts.Sum(p => p.ViewCount),
                TotalComments = totalComments,
                ApprovedComments = approvedComments,
                RecentPosts = userPosts.OrderByDescending(p => p.CreatedDate).Take(5).ToList()
            };

            return View(dashboardData);
        }
    }
}