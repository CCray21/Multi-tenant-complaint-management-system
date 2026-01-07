using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;
using MvcMovie.Models.ViewModels;
using System.Security.Claims;

namespace MvcMovie.Controllers
{
    [Authorize]
    public class ComplaintsController(CMSDbContext context) : Controller
    {
        private readonly CMSDbContext _context = context;

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateComplaintViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateComplaintViewModel model)
        {
            var (user, tenant, userId) = await GetCurrentUserAsync();

            if (!ModelState.IsValid)
                return View(model);

            byte[]? evidenceBytes = null;
            string? contentType = null;

            if (model.Evidence is { Length: > 0 })
            {
                const long maxBytes = 2 * 1024 * 1024;
                if (model.Evidence.Length > maxBytes)
                {
                    ModelState.AddModelError("", "Evidence file too large (max 2MB).");
                    return View(model);
                }

                var allowed = new[] { "image/jpeg", "image/png", "application/pdf" };
                if (!allowed.Contains(model.Evidence.ContentType))
                {
                    ModelState.AddModelError("", "Unsupported evidence file type.");
                    return View(model);
                }

                using var ms = new MemoryStream();
                await model.Evidence.CopyToAsync(ms);
                evidenceBytes = ms.ToArray();
                contentType = model.Evidence.ContentType;
            }

            var complaint = new Complaint
            {
                Tenant = tenant,

                CreatedForUserId = userId,
                CreatedByUserId = userId,

                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,

                Company = model.Company,
                Category = model.Category,
                Description = model.Description,
                DateOfIssue = model.DateOfIssue,
                PreferredContactMethod = model.PreferredContactMethod,

                Status = ComplaintStatus.Submitted,
                AssignedToUserId = null,
                EscalatedAt = null,
                ResolutionNotes = null,
                ResolvedAt = null,
                ConsumerConfirmed = false,
                ConfirmedAt = null,

                Evidence = evidenceBytes,
                ImageContentType = contentType
            };

            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = complaint.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {

            var (_, tenant, userId) = await GetCurrentUserAsync();

            var myComplaints = await _context.Complaints.AsNoTracking()
                .Where(c => c.Tenant == tenant && c.CreatedForUserId == userId)
                .OrderByDescending(c => c.Id)
                .ToListAsync();

            return View(myComplaints);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var (user, tenant, userId) = await GetCurrentUserAsync();

            var complaint = await _context.Complaints.AsNoTracking().FirstOrDefaultAsync(c =>
                c.Id == id &&
                c.Tenant == tenant &&
                (
                    c.CreatedForUserId == userId ||
                    c.CreatedByUserId == userId ||
                    User.IsInRole("HelpDeskAgent") ||
                    (User.IsInRole("Support") && c.AssignedToUserId == userId)
                ));

            if (complaint == null)
                return NotFound();

            return View(complaint);
        }
        private async Task<(User user, string tenant, int userId)> GetCurrentUserAsync()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out var userId))
                throw new InvalidOperationException("Missing/invalid NameIdentifier claim.");

            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);

            return user == null
                ? throw new InvalidOperationException($"Logged-in user id {userId} not found in database. Cookie is stale or login created wrong claim.")
                : ((User user, string tenant, int userId))(user, user.Tenant, userId);
        }

        private bool CanViewEvidence(User user, Complaint c)
        {
            if (c.Tenant != user.Tenant) return false;

            if (c.CreatedForUserId == user.Id) return true;
            if (c.CreatedByUserId == user.Id) return true;
            if (User.IsInRole("Support") && c.AssignedToUserId == user.Id) return true;
            if (User.IsInRole("HelpDeskAgent") && c.CreatedByUserId == user.Id) return true;
            return false;
        }

        [HttpGet]
        public async Task<IActionResult> Evidence(int id)
        {
            var (user, tenant, _) = await GetCurrentUserAsync();

            var complaint = await _context.Complaints.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.Tenant == tenant);

            if (complaint == null) return NotFound();
            if (complaint.Evidence == null || complaint.Evidence.Length == 0) return NotFound();
            if (!CanViewEvidence(user, complaint)) return Forbid();

            var contentType = string.IsNullOrWhiteSpace(complaint.ImageContentType)
                ? "application/octet-stream"
                : complaint.ImageContentType;

            return File(complaint.Evidence, contentType);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadEvidence(int id)
        {
            var (user, tenant, _) = await GetCurrentUserAsync();

            var complaint = await _context.Complaints.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.Tenant == tenant);

            if (complaint == null) return NotFound();
            if (complaint.Evidence == null || complaint.Evidence.Length == 0) return NotFound();
            if (!CanViewEvidence(user, complaint)) return Forbid();

            var contentType = string.IsNullOrWhiteSpace(complaint.ImageContentType)
                ? "application/octet-stream"
                : complaint.ImageContentType;

            var ext =
                contentType == "image/png" ? ".png" :
                contentType == "image/jpeg" ? ".jpg" :
                contentType == "application/pdf" ? ".pdf" :
                ".bin";

            var fileName = $"complaint-{complaint.Id}-evidence{ext}";
            return File(complaint.Evidence, contentType, fileName);
        }
        [Authorize(Roles = "HelpDeskAgent")]
        [HttpGet]
        public IActionResult CreateForCustomer()
        {
            return View(new PhoneComplaintViewModel());
        }
        [Authorize(Roles = "HelpDeskAgent")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateForCustomer(PhoneComplaintViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (agent, tenant, agentId) = await GetCurrentUserAsync();

            var customer = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.CustomerEmail && u.Tenant == tenant);

            if (customer == null)
            {
                customer = new User
                {
                    FullName = model.CustomerFullName ?? "Unknown Customer",
                    Email = model.CustomerEmail,
                    PhoneNumber = model.CustomerPhoneNumber,
                    Password = "TEMP",   //Would be substituted for email verification
                    Role = "Customer",
                    Tenant = tenant
                };

                _context.Users.Add(customer);
                await _context.SaveChangesAsync();
            }

            var complaint = new Complaint
            {
                Tenant = tenant,

                CreatedByUserId = agentId,
                CreatedForUserId = customer.Id,

                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,

                Company = model.Company,
                Category = model.Category,
                Description = model.Description,
                DateOfIssue = model.DateOfIssue,
                PreferredContactMethod = model.PreferredContactMethod,

                Status = ComplaintStatus.Submitted
            };

            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = complaint.Id });
        }
        [Authorize(Roles = "HelpDeskAgent")]
        [HttpGet]
        public async Task<IActionResult> MySubmitted()
        {
            var (agent, tenant, agentId) = await GetCurrentUserAsync();

            var complaints = await _context.Complaints.AsNoTracking()
                .Where(c => c.Tenant == tenant && c.CreatedByUserId == agentId)
                .OrderByDescending(c => c.Id)
                .ToListAsync();

            return View(complaints);
        }
        [Authorize(Roles = "Support")]
        [HttpGet]
        public async Task<IActionResult> MyAssigned()
        {
            var (_, tenant, supportId) = await GetCurrentUserAsync();

            var items = await _context.Complaints.AsNoTracking()
                .Where(c =>
                    c.Tenant == tenant &&
                    c.Status == ComplaintStatus.Assigned &&
                    c.AssignedToUserId == supportId)
                .OrderByDescending(c => c.EscalatedAt ?? DateTime.MinValue)
                .ToListAsync();

            return View(items);
        }
        [Authorize(Roles = "Support")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resolve(ResolveComplaintViewModel model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Details), new { id = model.Id });

            var (support, tenant, supportId) = await GetCurrentUserAsync();

            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c =>
                    c.Id == model.Id &&
                    c.Tenant == tenant &&
                    c.Status == ComplaintStatus.Assigned &&
                    c.AssignedToUserId == supportId);

            if (complaint == null) return NotFound();

            complaint.Status = ComplaintStatus.ResolvedPendingConfirmation;
            complaint.ResolutionNotes = model.ResolutionNotes;
            complaint.ResolvedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = complaint.Id });
        }

        [Authorize(Roles = "HelpDeskAgent")]
        [HttpGet("Complaints/Assign/{id}")]
        public async Task<IActionResult> Assign(int id)
        {
            var (agent, tenant, agentId) = await GetCurrentUserAsync();

            var complaint = await _context.Complaints.FirstOrDefaultAsync(c =>
                c.Id == id &&
                c.Tenant == tenant &&
                c.Status == ComplaintStatus.Submitted &&
                c.AssignedToUserId == null
            );

            if (complaint == null) return NotFound();

            var supportUsers = await _context.Users
            .Where(u => u.Tenant == tenant && u.Role == "Support")
            .Select(u => new { u.Id, u.FullName })
            .ToListAsync();


            ViewBag.SupportUsers = supportUsers;

            return View(new AssignComplaintViewModel { ComplaintId = complaint.Id });
        }
        [Authorize(Roles = "HelpDeskAgent")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(AssignComplaintViewModel model)
        {
            var (agent, tenant, agentId) = await GetCurrentUserAsync();

            var complaint = await _context.Complaints.FirstOrDefaultAsync(c =>
                c.Id == model.ComplaintId &&
                c.Tenant == tenant &&
                c.Status == ComplaintStatus.Submitted &&
                c.AssignedToUserId == null
            );

            if (complaint == null) return NotFound();

            var supportUserExists = await _context.Users.AnyAsync(u =>
                u.Id == model.SupportUserId &&
                u.Tenant == tenant &&
                u.Role == "Support");

            if (!supportUserExists)
                return BadRequest("Invalid support user.");

            complaint.AssignedToUserId = model.SupportUserId;
            complaint.Status = ComplaintStatus.Assigned;
            complaint.EscalatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = complaint.Id });
        }
        [Authorize(Roles = "HelpDeskAgent")]
        [HttpGet]
        public async Task<IActionResult> SubmittedQueue()
        {
            var (_, tenant, _) = await GetCurrentUserAsync();

            var complaints = await _context.Complaints.AsNoTracking()
                .Where(c =>
                    c.Tenant == tenant &&
                    c.Status == ComplaintStatus.Submitted &&
                    c.AssignedToUserId == null)
                .OrderByDescending(c => c.Id)
                .ToListAsync();

            return View(complaints);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmSolved(int id)
        {
            var (_, tenant, userId) = await GetCurrentUserAsync();

            var complaint = await _context.Complaints.FirstOrDefaultAsync(c =>
                c.Id == id &&
                c.Tenant == tenant &&
                c.CreatedForUserId == userId &&
                c.Status == ComplaintStatus.ResolvedPendingConfirmation);

            if (complaint == null) return NotFound();

            complaint.ConsumerConfirmed = true;
            complaint.ConfirmedAt = DateTime.UtcNow;
            complaint.Status = ComplaintStatus.Closed;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
