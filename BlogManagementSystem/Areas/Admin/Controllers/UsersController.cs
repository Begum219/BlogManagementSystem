using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BlogManagementSystem.Data;
using BlogManagementSystem.Models;

namespace BlogManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UsersController(UserManager<IdentityUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: Admin/Users
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var bannedUsers = await _context.BannedUsers.ToListAsync();

            ViewBag.BannedUsers = bannedUsers;
            return View(users);
        }

        // POST: Admin/Users/Ban/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ban(string id, int days = 7)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var existingBan = await _context.BannedUsers.FirstOrDefaultAsync(b => b.UserId == id);

            if (existingBan != null)
            {
                existingBan.BannedUntil = DateTime.Now.AddDays(days);
                _context.BannedUsers.Update(existingBan);
            }
            else
            {
                var bannedUser = new BannedUser
                {
                    UserId = id,
                    BannedDate = DateTime.Now,
                    BannedUntil = DateTime.Now.AddDays(days),
                    Reason = "Admin tarafından banlandi"
                };
                _context.BannedUsers.Add(bannedUser);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"{user.UserName} kullanıcısı {days} gün banlandı!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Users/Unban/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unban(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var bannedUser = await _context.BannedUsers.FirstOrDefaultAsync(b => b.UserId == id);
            if (bannedUser != null)
            {
                _context.BannedUsers.Remove(bannedUser);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{user.UserName} kullanıcısının banı kaldırıldı!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Users/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            try
            {
                // 1. Kullanıcının yazılarını sil
                var userPosts = await _context.Posts
                    .Where(p => p.WriterId == id)
                    .ToListAsync();
                _context.Posts.RemoveRange(userPosts);
                await _context.SaveChangesAsync();

                // 2. Kullanıcının yorumlarını sil
                var userComments = await _context.Comments
                    .Where(c => c.UserId == id)
                    .ToListAsync();
                _context.Comments.RemoveRange(userComments);
                await _context.SaveChangesAsync();

                // 3. Ban tablosundan sil
                var bannedUser = await _context.BannedUsers
                    .FirstOrDefaultAsync(b => b.UserId == id);
                if (bannedUser != null)
                {
                    _context.BannedUsers.Remove(bannedUser);
                    await _context.SaveChangesAsync();
                }

                // 4. Kullanıcıyı sil
                var result = await _userManager.DeleteAsync(user);

                if (result.Succeeded)
                {
                    TempData["Success"] = $"{user.UserName} kullanıcısı ve tüm verileri silindi!";
                }
                else
                {
                    TempData["Error"] = "Kullanıcı silinirken hata oluştu!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Hata: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}