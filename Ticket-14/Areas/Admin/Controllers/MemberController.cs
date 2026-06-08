using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using Ticket_14.DAL.Context;
using Ticket_14.Migrations;
using Ticket_14.Models;
using Ticket_14.Utilities.Extentions;
using Ticket_14.ViewModels;

namespace Ticket_14.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            HomeVM vm = new HomeVM
            {
                Members = _context.Members.ToList()
            };

            return View(vm);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if (!ModelState.IsValid) return View(createVM);

            if (!createVM.Image.ValidateType("image/"))        
            {
                ModelState.AddModelError("Image", "Şəkil formatı düzgün deyil!");
                return View(createVM);
            };

            if(!createVM.Image.ValidateSize(3, Utilities.Enums.FileSize.MB))
            {
                ModelState.AddModelError("Image", "Fayl ölçüsü 3MB-dan kiçik olmalıdır!");
                return View(createVM);
            }

            string filePath = await createVM.Image.SaveFile(_env.WebRootPath, "member");

            Member member = new Member
            {
                FullName = createVM.FullName,
                Designation = createVM.Designation,
                ImagePath = filePath
            };

            await _context.AddAsync(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            Member? member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            EditVM vm = new EditVM
            {
                FullName = member.FullName,
                Designation = member.Designation,
                CurrentImage = member.ImagePath
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, EditVM editVM)
        {
            if (id == null) return NotFound();

            Member? member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            if (editVM.CurrentImage != null)
            {
                if (!editVM.Image.ValidateType("image/"))
                {
                    ModelState.AddModelError("Image", "Şəkil formatı düzgün deyil!");
                    return View(editVM);
                }
                ;

                if (!editVM.Image.ValidateSize(3, Utilities.Enums.FileSize.MB))
                {
                    ModelState.AddModelError("Image", "Fayl ölçüsü 3MB-dan kiçik olmalıdır!");
                    return View(editVM);
                }

                if (!string.IsNullOrEmpty(member.ImagePath))
                {
                    FileValidator.Delete(_env.WebRootPath, "member", member.ImagePath);
                }

                member.ImagePath = await editVM.Image.SaveFile(_env.WebRootPath, "member");
            }

            member.FullName = editVM.FullName;
            member.Designation = editVM.Designation;

            _context.Members.Update(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            Member? member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            if (!string.IsNullOrEmpty(member.ImagePath))
                FileValidator.Delete(_env.WebRootPath, "member", member.ImagePath);

            _context.Remove(member);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
