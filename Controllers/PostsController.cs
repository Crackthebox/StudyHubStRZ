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

    public PostsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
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
    public async Task<IActionResult> Create([Bind("Title,Subject,TextContent")] Post post)
    {
        ModelState.Remove(nameof(Post.UserId));
        ModelState.Remove(nameof(Post.User));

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
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Subject,TextContent")] Post updatedPost)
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

        if (!ModelState.IsValid)
        {
            return View(updatedPost);
        }

        existingPost.Title = updatedPost.Title;
        existingPost.Subject = updatedPost.Subject;
        existingPost.TextContent = updatedPost.TextContent;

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

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}