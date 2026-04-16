using System;
using System.Collections.Generic;
using System.Linq;
using CampusAnnouncementsApp.Models;

namespace CampusAnnouncementsApp.Services
{
    public class AnnouncementService
    {
        private static List<Announcement> _announcements = new List<Announcement>
        {
            new Announcement { Id = 1, Title = "Exam Schedule Released", Message = "Check portal for exam dates.", PostedDate = DateTime.Now },
            new Announcement { Id = 2, Title = "Campus Closure", Message = "Campus closed Friday due to maintenance.", PostedDate = DateTime.Now }
        };

        public List<Announcement> GetAll()
        {
            return _announcements.OrderByDescending(a => a.PostedDate).ToList();
        }

        public Announcement GetById(int id)
        {
            return _announcements.FirstOrDefault(a => a.Id == id);
        }

        public void Add(Announcement announcement)
        {
            announcement.Id = _announcements.Max(a => a.Id) + 1;
            announcement.PostedDate = DateTime.Now;
            _announcements.Add(announcement);
        }
    }
}