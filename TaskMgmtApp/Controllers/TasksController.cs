using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskMgmtApp.Data;
using TaskMgmtApp.Models;
using TaskMgmtApp.Services;

namespace TaskMgmtApp.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;

        public TasksController(ApplicationDbContext context,
                               UserManager<ApplicationUser> userManager,
                               IFileService fileService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
        }

        // GET: Tasks
        public async Task<IActionResult> Index()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            var query = _context.TaskItems
                .Include(t => t.AssignedUser)
                .AsQueryable();

            if (!isAdmin)
            {
                query = query.Where(t => t.AssignedUserId == currentUserId);
            }

            var tasks = await query.ToListAsync();
            return View(tasks);
        }

        // GET: Tasks/Create
        public IActionResult Create()
        {
            ViewBag.Users = _context.Users.ToList();
            return View();
        }

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem model, IFormFile? attachment)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Validate DueDate
            if (model.DueDate <= DateTime.UtcNow)
            {
                ModelState.AddModelError("DueDate", "Due date must be a future date");
            }

            // 2. Validate AssignedUserId exists
            var assignedUser = await _userManager.FindByIdAsync(model.AssignedUserId);
            if (assignedUser == null)
            {
                ModelState.AddModelError("AssignedUserId", "Assigned user does not exist");
            }

            if (ModelState.IsValid)
            {
                // File upload if present
                if (attachment != null && attachment.Length > 0)
                {
                    model.AttachmentPath = await _fileService.SaveFileAsync(
                        attachment, "attachments");
                }

                model.CreatedAt = DateTime.UtcNow;
                model.CreatedByUserId = currentUserId;

                _context.Add(model);
                await _context.SaveChangesAsync();

                // Save audit log
                await SaveAuditLog("Create", model.Id, currentUserId);

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var taskItem = await _context.TaskItems.FindAsync(id);
            if (taskItem == null) return NotFound();

            return View(taskItem);
        }

        // POST: Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem model, IFormFile? attachment)
        {
            if (id != model.Id) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Validate DueDate
            if (model.DueDate <= DateTime.UtcNow)
            {
                ModelState.AddModelError("DueDate", "Due date must be a future date");
            }

            // 2. Validate AssignedUserId exists
            var assignedUser = await _userManager.FindByIdAsync(model.AssignedUserId);
            if (assignedUser == null)
            {
                ModelState.AddModelError("AssignedUserId", "Assigned user does not exist");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var taskItem = await _context.TaskItems.FindAsync(id);
                    if (taskItem == null) return NotFound();

                    taskItem.Title = model.Title;
                    taskItem.Description = model.Description;
                    taskItem.AssignedUserId = model.AssignedUserId;
                    taskItem.Status = model.Status;
                    taskItem.DueDate = model.DueDate;

                    // If new file uploaded
                    if (attachment != null && attachment.Length > 0)
                    {
                        taskItem.AttachmentPath = await _fileService.SaveFileAsync(
                            attachment, "attachments");
                    }

                    taskItem.ModifiedAt = DateTime.UtcNow;
                    taskItem.ModifiedByUserId = currentUserId;

                    _context.Update(taskItem);
                    await _context.SaveChangesAsync();

                    // Save audit log
                    await SaveAuditLog("Edit", taskItem.Id, currentUserId);

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskItemExists(model.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            return View(model);
        }

        // GET: Tasks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var taskItem = await _context.TaskItems
                .Include(t => t.AssignedUser)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (taskItem == null) return NotFound();

            return View(taskItem);
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var taskItem = await _context.TaskItems.FindAsync(id);
            if (taskItem != null)
            {
                _context.TaskItems.Remove(taskItem);
                await _context.SaveChangesAsync();

                await SaveAuditLog("Delete", taskItem.Id, currentUserId);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TaskItemExists(int id)
        {
            return _context.TaskItems.Any(e => e.Id == id);
        }

        private async Task SaveAuditLog(string action, int taskId, string userId)
        {
            var log = new AuditLog
            {
                Action = action,
                TaskItemId = taskId,
                UserId = userId,
                Timestamp = DateTime.UtcNow
            };
            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}

