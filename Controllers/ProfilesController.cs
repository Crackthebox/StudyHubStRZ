using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudyHub.Models;
using StudyHub.ViewModels;

namespace StudyHub.Controllers
{
    public class ProfilesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public ProfilesController(UserManager<ApplicationUser> userManager, IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _environment = environment;
        }

        // GET: /Profiles/MyProfile
        // Punctul de intrare din navbar pentru utilizatorul logat
        [Authorize]
        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Dacă studentul nu și-a completat încă profilul obligatoriu, îl trimitem la Edit (creare profil)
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

        // GET: /Profiles/Details/{id}
        [AllowAnonymous]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        // GET: /Profiles/Edit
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

        // POST: /Profiles/Edit
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // 1. Validare poză obligatorie: dacă nu are încă o poză personalizată și nici nu a încărcat una acum
            bool hasCustomPhoto = !string.IsNullOrEmpty(user.ProfileImageUrl)
                                  && user.ProfileImageUrl != "/images/default-avatar.png";

            if (model.ProfileImage == null && !hasCustomPhoto)
            {
                ModelState.AddModelError(nameof(model.ProfileImage), "Poza de profil este obligatorie.");
            }

            // 2. Validare format și dimensiune fișier (dacă a fost selectată o imagine)
            if (model.ProfileImage != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.ProfileImage.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(nameof(model.ProfileImage), "Sunt permise doar imagini (.jpg, .jpeg, .png, .webp).");
                }

                if (model.ProfileImage.Length > 5 * 1024 * 1024) // 5 MB
                {
                    ModelState.AddModelError(nameof(model.ProfileImage), "Imaginea nu poate depăși 5 MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                model.CurrentProfileImageUrl = user.ProfileImageUrl;
                return View(model);
            }

            // 3. Salvarea imaginii pe disc în wwwroot/uploads/profiles/
            if (model.ProfileImage != null)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(uploadsFolder); // Creează folderul dacă nu există

                string uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ProfileImage.FileName)}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfileImage.CopyToAsync(fileStream);
                }

                // Ștergem vechea poză de pe disc (dacă nu era avatarul implicit)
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

            // 4. Actualizarea câmpurilor în baza de date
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
