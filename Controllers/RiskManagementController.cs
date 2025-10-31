using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MissingReport.Models;

namespace MissingReport.Controllers
{
    public class RiskManagementController : Controller
    {
        // Static list simulating a database
        private static List<MissingReportEntry> _reports = new List<MissingReportEntry>
        {
            new MissingReportEntry { Id = 1, Name = "Marlo Santos", Age = 21, DateMissing = new DateTime(2025, 1, 6), LastSeenLocation = "Barangay Park", Gender = "Male", Description = "Wearing a blue jacket.", Address = "Street 1", ContactNumber = "09170000001", Status = "Found", PhotoUrl = "" },
            new MissingReportEntry { Id = 2, Name = "John Domingo", Age = 19, DateMissing = new DateTime(2025, 8, 16), LastSeenLocation = "Near Church", Gender = "Male", Description = "Black shirt, 5'6\".", Address = "Street 2", ContactNumber = "09170000002", Status = "Found", PhotoUrl = "" },
            new MissingReportEntry { Id = 3, Name = "Anna Reyes", Age = 30, DateMissing = new DateTime(2025, 2, 12), LastSeenLocation = "Market Place", Gender = "Female", Description = "Red dress, long hair.", Address = "Street 3", ContactNumber = "09170000003", Status = "Missing", PhotoUrl = "" },
            new MissingReportEntry { Id = 4, Name = "Juan dela Cruz", Age = 45, DateMissing = new DateTime(2025, 10, 1), LastSeenLocation = "Bus Stop", Gender = "Male", Description = "White polo shirt, glasses.", Address = "Street 4", ContactNumber = "09170000004", Status = "Missing", PhotoUrl = "" },
        };

        // GET: /RiskManagement/MissingReport
        public ActionResult MissingReport()
        {
            return View(_reports.ToList());
        }

        // POST: Add new report
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitNewReport(MissingReportEntry newReport)
        {
            if (ModelState.IsValid)
            {
                newReport.Id = _reports.Any() ? _reports.Max(r => r.Id) + 1 : 1;
                newReport.Status = "Missing";
                _reports.Add(newReport);
                return RedirectToAction("MissingReport", new { submitted = true });
            }
            return RedirectToAction("MissingReport");
        }

        // POST: Update existing report
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateReport(MissingReportEntry updatedReport)
        {
            if (ModelState.IsValid)
            {
                var existing = _reports.FirstOrDefault(r => r.Id == updatedReport.Id);
                if (existing != null)
                {
                    existing.Name = updatedReport.Name;
                    existing.Age = updatedReport.Age;
                    existing.DateMissing = updatedReport.DateMissing;
                    existing.LastSeenLocation = updatedReport.LastSeenLocation;
                    existing.Gender = updatedReport.Gender;
                    existing.Description = updatedReport.Description;
                    existing.Address = updatedReport.Address;
                    existing.ContactNumber = updatedReport.ContactNumber;

                    return RedirectToAction("MissingReport", new { updated = true });
                }
            }
            return RedirectToAction("MissingReport");
        }

        // GET: Delete report
        public ActionResult DeleteReport(int id)
        {
            _reports.RemoveAll(r => r.Id == id);
            return RedirectToAction("MissingReport", new { deleted = true });
        }
    }
}
