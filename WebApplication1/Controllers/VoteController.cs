using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EVotingSystem.Data;
using EVotingSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace EVotingSystem.Controllers
{
    public class VoteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VoteController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        private bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetString("UserRole") == "User";
        }

        private int GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 0;
        }

        
        public async Task<IActionResult> Index()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            var user = await _context.Users.FindAsync(userId);

            if (user.HasVoted)
            {
                TempData["Info"] = "You have already cast your vote!";
                return RedirectToAction("ThankYou");
            }

            var candidates = await _context.Candidates
                .Where(c => c.IsActive)
                .ToListAsync();

            return View(candidates);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CastVote(int candidateId)
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            var userId = GetUserId();
            var user = await _context.Users.FindAsync(userId);

            if (user.HasVoted)
            {
                TempData["Error"] = "You have already cast your vote!";
                return RedirectToAction("Index");
            }

            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate == null || !candidate.IsActive)
            {
                TempData["Error"] = "Invalid candidate selected.";
                return RedirectToAction("Index");
            }

            
            var vote = new Vote
            {
                UserId = userId,
                CandidateId = candidateId
            };

            _context.Votes.Add(vote);

            
            candidate.VoteCount++;

           
            user.HasVoted = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Your vote has been recorded successfully!";
            return RedirectToAction("ThankYou");
        }

        
        public IActionResult ThankYou()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");

            return View();
        }
    }
}