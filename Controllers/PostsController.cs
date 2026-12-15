using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyHub.Data;
using StudyHub.Models;

namespace StudyHub.Controllers;

public class PostsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;

    private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private static readonly string[] AllowedVideoExtensions = { ".mp4", ".webm", ".ogg" };
    private const long MaxImageBytes = 5 * 1024 * 1024;
    private const long MaxVideoBytes = 50 * 1024 * 1024;

    public PostsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? subject)
    {
        var query = _context.Posts
            .Include(p => p.User)
            .Include(p => p.Comments)
            .Include(p => p.Reactions)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(subject))
        {
            query = query.Where(p => p.Subject.Contains(subject));
            ViewData["CurrentSubject"] = subject;
        }

        var posts = await query
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(posts);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var post = await _context.Posts
            .Include(p => p.User)
            .Include(p => p.Comments.OrderByDescending(c => c.CreatedAt))
                .ThenInclude(c => c.User)
            .Include(p => p.Reactions)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        return View(post);
    }

    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(60 * 1024 * 1024)]
    public async Task<IActionResult> Create([Bind("Title,Subject,TextContent,YoutubeUrl,ImageFile,VideoFile")] Post post)
    {
        ModelState.Remove(nameof(Post.UserId));
        ModelState.Remove(nameof(Post.User));

        ValidateMediaFiles(post.ImageFile, post.VideoFile);

        string? normalizedYoutubeUrl = null;
        if (!string.IsNullOrWhiteSpace(post.YoutubeUrl))
        {
            normalizedYoutubeUrl = ConvertToYoutubeEmbedUrl(post.YoutubeUrl);
            if (normalizedYoutubeUrl == null)
            {
                ModelState.AddModelError(nameof(Post.YoutubeUrl), "Link-ul YouTube nu este valid.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(post);
        }

        var currentUserId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
        {
            return Challenge();
        }

        post.UserId = currentUserId;
        post.CreatedAt = DateTime.UtcNow;
        post.YoutubeUrl = normalizedYoutubeUrl;

        if (post.ImageFile != null && post.ImageFile.Length > 0)
        {
            post.ImagePath = await SaveFileAsync(post.ImageFile);
        }

        if (post.VideoFile != null && post.VideoFile.Length > 0)
        {
            post.VideoPath = await SaveFileAsync(post.VideoFile);
        }

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var post = await _context.Posts.FindAsync(id);
        if (post == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (post.UserId != currentUserId)
        {
            return Forbid();
        }

        return View(post);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(60 * 1024 * 1024)]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Subject,TextContent,YoutubeUrl,ImageFile,VideoFile,RemoveImage,RemoveVideo")] Post updatedPost)
    {
        if (id != updatedPost.Id)
        {
            return NotFound();
        }

        var existingPost = await _context.Posts.FindAsync(id);
        if (existingPost == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (existingPost.UserId != currentUserId)
        {
            return Forbid();
        }

        ModelState.Remove(nameof(Post.UserId));
        ModelState.Remove(nameof(Post.User));

        ValidateMediaFiles(updatedPost.ImageFile, updatedPost.VideoFile);

        string? normalizedYoutubeUrl = null;
        if (!string.IsNullOrWhiteSpace(updatedPost.YoutubeUrl))
        {
            normalizedYoutubeUrl = ConvertToYoutubeEmbedUrl(updatedPost.YoutubeUrl);
            if (normalizedYoutubeUrl == null)
            {
                ModelState.AddModelError(nameof(Post.YoutubeUrl), "Link-ul YouTube nu este valid.");
            }
        }

        if (!ModelState.IsValid)
        {
            updatedPost.ImagePath = existingPost.ImagePath;
            updatedPost.VideoPath = existingPost.VideoPath;
            return View(updatedPost);
        }

        existingPost.Title = updatedPost.Title;
        existingPost.Subject = updatedPost.Subject;
        existingPost.TextContent = updatedPost.TextContent;
        existingPost.YoutubeUrl = normalizedYoutubeUrl;

        if (updatedPost.RemoveImage && !string.IsNullOrEmpty(existingPost.ImagePath))
        {
            DeletePhysicalFile(existingPost.ImagePath);
            existingPost.ImagePath = null;
        }

        if (updatedPost.ImageFile != null && updatedPost.ImageFile.Length > 0)
        {
            if (!string.IsNullOrEmpty(existingPost.ImagePath))
            {
                DeletePhysicalFile(existingPost.ImagePath);
            }
            existingPost.ImagePath = await SaveFileAsync(updatedPost.ImageFile);
        }

        if (updatedPost.RemoveVideo && !string.IsNullOrEmpty(existingPost.VideoPath))
        {
            DeletePhysicalFile(existingPost.VideoPath);
            existingPost.VideoPath = null;
        }

        if (updatedPost.VideoFile != null && updatedPost.VideoFile.Length > 0)
        {
            if (!string.IsNullOrEmpty(existingPost.VideoPath))
            {
                DeletePhysicalFile(existingPost.VideoPath);
            }
            existingPost.VideoPath = await SaveFileAsync(updatedPost.VideoFile);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = existingPost.Id });
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var post = await _context.Posts
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (post.UserId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return View(post);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (post.UserId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (!string.IsNullOrEmpty(post.ImagePath))
        {
            DeletePhysicalFile(post.ImagePath);
        }

        if (!string.IsNullOrEmpty(post.VideoPath))
        {
            DeletePhysicalFile(post.VideoPath);
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private void ValidateMediaFiles(IFormFile? imageFile, IFormFile? videoFile)
    {
        if (imageFile != null && imageFile.Length > 0)
        {
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(ext))
            {
                ModelState.AddModelError(nameof(Post.ImageFile), "Format imagine neacceptat. Folosește JPG, PNG, GIF sau WEBP.");
            }
            else if (imageFile.Length > MaxImageBytes)
            {
                ModelState.AddModelError(nameof(Post.ImageFile), "Imaginea depășește limita maximă de 5 MB.");
            }
        }

        if (videoFile != null && videoFile.Length > 0)
        {
            var ext = Path.GetExtension(videoFile.FileName).ToLowerInvariant();
            if (!AllowedVideoExtensions.Contains(ext))
            {
                ModelState.AddModelError(nameof(Post.VideoFile), "Format video neacceptat. Folosește MP4, WEBM sau OGG.");
            }
            else if (videoFile.Length > MaxVideoBytes)
            {
                ModelState.AddModelError(nameof(Post.VideoFile), "Fișierul video depășește limita maximă de 50 MB.");
            }
        }
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "posts");
        Directory.CreateDirectory(uploadsFolder);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/posts/{uniqueFileName}";
    }

    private void DeletePhysicalFile(string relativePath)
    {
        var trimmedPath = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(_environment.WebRootPath, trimmedPath);

        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }

    private static string? ConvertToYoutubeEmbedUrl(string url)
    {
        var trimmed = url.Trim();
        var match = Regex.Match(
            trimmed,
            @"^(?:https?:\/\/)?(?:www\.|m\.)?(?:youtube\.com\/(?:watch\?(?:.*&)?v=|embed\/|shorts\/)|youtu\.be\/)([a-zA-Z0-9_-]{11})(?:[&?#].*)?$",
            RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            return null;
        }

        return $"https://www.youtube.com/embed/{match.Groups[1].Value}";
    }
}