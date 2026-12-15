using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyHub.Data;
using StudyHub.Models;

namespace StudyHub.Controllers;

public class StudyGroupsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public StudyGroupsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.StudyGroups
            .Include(g => g.Moderator)
            .Include(g => g.Members)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(g => g.Name.Contains(search) || g.Subject.Contains(search));
            ViewData["CurrentSearch"] = search;
        }

        var groups = await query
            .OrderByDescending(g => g.CreatedAt)
            .ToListAsync();

        return View(groups);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var group = await _context.StudyGroups
            .Include(g => g.Moderator)
            .Include(g => g.Members)
                .ThenInclude(m => m.User)
            .Include(g => g.Messages.OrderByDescending(m => m.CreatedAt))
                .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group == null)
        {
            return NotFound();
        }

        return View(group);
    }

    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Subject")] StudyGroup studyGroup)
    {
        ModelState.Remove(nameof(StudyGroup.ModeratorId));
        ModelState.Remove(nameof(StudyGroup.Moderator));

        if (!ModelState.IsValid)
        {
            return View(studyGroup);
        }

        var currentUserId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(currentUserId))
        {
            return Challenge();
        }

        studyGroup.ModeratorId = currentUserId;
        studyGroup.CreatedAt = DateTime.UtcNow;

        _context.StudyGroups.Add(studyGroup);
        await _context.SaveChangesAsync();

        var creatorMembership = new GroupMember
        {
            StudyGroupId = studyGroup.Id,
            UserId = currentUserId,
            Status = RequestStatus.Accepted,
            RequestedAt = DateTime.UtcNow
        };

        _context.GroupMembers.Add(creatorMembership);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = studyGroup.Id });
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var group = await _context.StudyGroups
            .Include(g => g.Moderator)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (group.ModeratorId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return View(group);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var group = await _context.StudyGroups.FindAsync(id);
        if (group == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (group.ModeratorId != currentUserId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        _context.StudyGroups.Remove(group);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}