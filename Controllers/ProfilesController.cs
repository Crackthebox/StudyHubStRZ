using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyHub.Data;
using StudyHub.Models;
using StudyHub.ViewModels;

namespace StudyHub.Controllers
{
    public class ProfilesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProfilesController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _context = context;
            _environment = environment;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(string? searchString)
        {
            ViewData["CurrentFilter"] = searchString;

            var query = _context.Users
                .Where(u => u.Email != "admin@studyhub.ro")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                string trimmedSearch = searchString.Trim();
                query = query.Where(u => u.FullName.Contains(trimmedSearch));
            }

            var students = await query
                .OrderBy(u => u.FullName)
                .ToListAsync();

            return View(students);
        }

        [Authorize]
        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            bool isProfileIncomplete = string.IsNullOrWhiteSpace(user.Description)
                                       || string.IsNullOrWhiteSpace(user.Faculty)
                                       || user.StudyYear == null;

            if (isProfileIncomplete)
            {
                TempData["InfoMessage"] = "Completează-ți datele de profil pentru a activa contul de student.";
                return RedirectToAction(nameof(Edit));
            }

            return RedirectToAction(nameof(Details), new { id = user.Id });
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var targetUser = await _userManager.FindByIdAsync(id);
            if (targetUser == null) return NotFound();

            var currentUserId = _userManager.GetUserId(User);
            bool isOwner = currentUserId != null && currentUserId == targetUser.Id;
            bool isAdmin = User.IsInRole("Admin");

            string followStatus = "None";
            bool isAcceptedFollower = false;

            if (currentUserId != null && !isOwner)
            {
                var followRelation = await _context.UserFollows
                    .FirstOrDefaultAsync(f => f.FollowerId == currentUserId && f.FollowedId == targetUser.Id);

                if (followRelation != null)
                {
                    followStatus = followRelation.Status == RequestStatus.Accepted ? "Accepted" : "Pending";
                    isAcceptedFollower = followRelation.Status == RequestStatus.Accepted;
                }
            }

            bool canViewFull = targetUser.IsPublic || isOwner || isAdmin || isAcceptedFollower;

            var posts = new List<Post>();
            if (canViewFull)
            {
                posts = await _context.Posts
                    .Where(p => p.UserId == targetUser.Id)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();
            }

            var viewModel = new ProfileDetailsViewModel
            {
                User = targetUser,
                CanViewFullProfile = canViewFull,
                IsOwner = isOwner,
                FollowStatus = followStatus,
                Posts = posts
            };

            return View(viewModel);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var viewModel = new EditProfileViewModel
            {
                FullName = user.FullName,
                Description = user.Description ?? string.Empty,
                Faculty = user.Faculty ?? string.Empty,
                StudyYear = user.StudyYear,
                IsPublic = user.IsPublic,
                CurrentProfileImageUrl = user.ProfileImageUrl
            };

            return View(viewModel);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            bool hasCustomPhoto = !string.IsNullOrEmpty(user.ProfileImageUrl)
                                  && user.ProfileImageUrl != "/images/default-avatar.png";

            if (model.ProfileImage == null && !hasCustomPhoto)
            {
                ModelState.AddModelError(nameof(model.ProfileImage), "Poza de profil este obligatorie.");
            }

            if (model.ProfileImage != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.ProfileImage.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(nameof(model.ProfileImage), "Sunt permise doar imagini (.jpg, .jpeg, .png, .webp).");
                }

                if (model.ProfileImage.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(model.ProfileImage), "Imaginea nu poate depăși 5 MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                model.CurrentProfileImageUrl = user.ProfileImageUrl;
                return View(model);
            }

            if (model.ProfileImage != null)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ProfileImage.FileName)}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfileImage.CopyToAsync(fileStream);
                }

                if (hasCustomPhoto)
                {
                    string oldFilePath = Path.Combine(_environment.WebRootPath, user.ProfileImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                user.ProfileImageUrl = $"/uploads/profiles/{uniqueFileName}";
            }

            user.FullName = model.FullName;
            user.Description = model.Description;
            user.Faculty = model.Faculty;
            user.StudyYear = model.StudyYear;
            user.IsPublic = model.IsPublic;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Profilul a fost salvat cu succes!";
                return RedirectToAction(nameof(Details), new { id = user.Id });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            model.CurrentProfileImageUrl = user.ProfileImageUrl;
            return View(model);
        }
    }
}
