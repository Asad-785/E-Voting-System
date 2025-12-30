using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EVotingSystem.Data;
using EVotingSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace EVotingSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        
        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalCandidates = await _context.Candidates.CountAsync();
            ViewBag.TotalVotes = await _context.Votes.CountAsync();
            ViewBag.ActiveUsers = await _context.Users.CountAsync(u => u.IsActive);

            return View();
        }

        
        public async Task<IActionResult> ManageUsers()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            var users = await _context.Users.OrderByDescending(u => u.RegistrationDate).ToListAsync();
            return View(users);
        }

        
        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("ManageUsers");
        }

        
        public async Task<IActionResult> ManageCandidates()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            var candidates = await _context.Candidates.ToListAsync();
            return View(candidates);
        }

      
        public IActionResult CreateCandidate()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCandidate(Candidate candidate)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            if (ModelState.IsValid)
            {
                _context.Add(candidate);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Candidate created successfully!";
                return RedirectToAction("ManageCandidates");
            }
            return View(candidate);
        }

        
        public async Task<IActionResult> EditCandidate(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null)
                return NotFound();

            return View(candidate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCandidate(Candidate candidate)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            if (ModelState.IsValid)
            {
                _context.Update(candidate);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Candidate updated successfully!";
                return RedirectToAction("ManageCandidates");
            }
            return View(candidate);
        }

        
        [HttpPost]
        public async Task<IActionResult> DeleteCandidate(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate != null)
            {
                _context.Candidates.Remove(candidate);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("ManageCandidates");
        }

        
        public async Task<IActionResult> Results()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("AdminLogin", "Account");

            var candidates = await _context.Candidates
                .OrderByDescending(c => c.VoteCount)
                .ToListAsync();

            return View(candidates);
        }
    }
}