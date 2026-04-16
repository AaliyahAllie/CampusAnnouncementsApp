using Microsoft.AspNetCore.Mvc;
using CampusAnnouncementsApp.Models;
using CampusAnnouncementsApp.Services;

namespace CampusAnnouncementsApp.Controllers
{
    public class AnnouncementsController : Controller
    {
        private readonly AnnouncementService _service;

        public AnnouncementsController(AnnouncementService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var announcements = _service.GetAll();
            return View(announcements);
        }

        public IActionResult Details(int id)
        {
            var announcement = _service.GetById(id);
            if (announcement == null) return NotFound();

            return View(announcement);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Announcement announcement)
        {
            if (ModelState.IsValid)
            {
                _service.Add(announcement);
                return RedirectToAction(nameof(Index));
            }

            return View(announcement);
        }
    }
}