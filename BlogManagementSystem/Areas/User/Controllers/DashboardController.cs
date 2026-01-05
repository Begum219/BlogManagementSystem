using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BlogManagementSystem.Data;
using System.Security.Claims;

namespace BlogManagementSystem.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "User,Writer,Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: User/Dashboard
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Kullanıcının yaptığı yorumları getir
            var userComments = await _context.Comments
                .Where(c => c.UserId == userId)
                .Include(c => c.Post)
                .ToListAsync();

            // Kullanıcının izlediği yazıları (yorum yaptığı yazılar)
            var followedPosts = userComments.Select(c => c.Post).Distinct().ToList();

            var dashboardData = new
            {
                TotalComments = userComments.Count,
                ApprovedComments = userComments.Where(c => c.IsApproved).Count(),
                PendingComments = userComments.Where(c => !c.IsApproved).Count(),
                FollowedPosts = followedPosts.Count,
                RecentComments = userComments.OrderByDescending(c => c.CreatedDate).Take(5).ToList()
            };

            return View(dashboardData);
        }
    }
}