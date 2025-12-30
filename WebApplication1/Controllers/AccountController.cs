using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EVotingSystem.Data;
using EVotingSystem.Models;
using System.Threading.Tasks;
using System;

namespace EVotingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Register()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User user, string Password)
        {
            try
            {
                
                ModelState.Remove("PasswordHash");

               
                if (string.IsNullOrWhiteSpace(Password))
                {
                    ModelState.AddModelError("Password", "Password is required.");
                    return View(user);
                }

                if (Password.Length < 6)
                {
                    ModelState.AddModelError("Password", "Password must be at least 6 characters long.");
                    return View(user);
                }

                
                if (!ModelState.IsValid)
                {
                    var errors = string.Join(", ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));
                    TempData["Error"] = $"Validation errors: {errors}";
                    return View(user);
                }

                
                var existingUser = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.CNIC == user.CNIC);

                if (existingUser != null)
                {
                    ModelState.AddModelError("CNIC", "This CNIC is already registered.");
                    return View(user);
                }

                
                var existingEmail = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Email == user.Email);

                if (existingEmail != null)
                {
                    ModelState.AddModelError("Email", "This email is already registered.");
                    return View(user);
                }

                
                var newUser = new User
                {
                    CNIC = user.CNIC?.Trim(),
                    FullName = user.FullName?.Trim(),
                    Email = user.Email?.Trim(),
                    PhoneNumber = user.PhoneNumber?.Trim(),
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password),
                    RegistrationDate = DateTime.Now,
                    HasVoted = false,
                    IsActive = true
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }
            catch (DbUpdateException dbEx)
            {
                
                var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                ModelState.AddModelError("", $"Database error: {innerMessage}");

                
                Console.WriteLine($"DbUpdateException: {dbEx}");
                Console.WriteLine($"Inner Exception: {dbEx.InnerException}");

                return View(user);
            }
            catch (Exception ex)
            {
                
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError("", $"Registration error: {innerMessage}");

                
                Console.WriteLine($"Exception: {ex}");
                Console.WriteLine($"Inner Exception: {ex.InnerException}");

                return View(user);
            }
        }

       
        public IActionResult Login()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string CNIC, string Password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CNIC) || string.IsNullOrWhiteSpace(Password))
                {
                    TempData["Error"] = "CNIC and Password are required.";
                    return View();
                }

                var user = await _context.Users.FirstOrDefaultAsync(u => u.CNIC == CNIC);

                if (user != null && BCrypt.Net.BCrypt.Verify(Password, user.PasswordHash))
                {
                    if (!user.IsActive)
                    {
                        TempData["Error"] = "Your account has been deactivated. Please contact administrator.";
                        return View();
                    }

      
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    HttpContext.Session.SetString("UserName", user.FullName);
                    HttpContext.Session.SetString("UserRole", "User");

                    TempData["Success"] = "Login successful!";
                    return RedirectToAction("Index", "Vote");
                }

                TempData["Error"] = "Invalid CNIC or Password.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Login error: {ex.Message}";
            }

            return View();
        }

        public IActionResult AdminLogin()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin(string Username, string Password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    TempData["Error"] = "Username and Password are required.";
                    return View();
                }

                var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Username == Username);

                if (admin != null && BCrypt.Net.BCrypt.Verify(Password, admin.PasswordHash))
                {
                    if (!admin.IsActive)
                    {
                        TempData["Error"] = "Your account has been deactivated.";
                        return View();
                    }

                  
                    HttpContext.Session.SetInt32("AdminId", admin.Id);
                    HttpContext.Session.SetString("AdminName", admin.Username);
                    HttpContext.Session.SetString("UserRole", "Admin");

                    TempData["Success"] = "Admin login successful!";
                    return RedirectToAction("Dashboard", "Admin");
                }

                TempData["Error"] = "Invalid Username or Password.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Admin login error: {ex.Message}";
            }

            return View();
        }

        
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }
    }
}