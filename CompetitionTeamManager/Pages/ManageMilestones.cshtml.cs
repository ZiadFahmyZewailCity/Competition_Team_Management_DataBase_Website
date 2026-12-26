using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class ManageMilestonesModel : PageModel
    {
        private DB_class DB;
        public DataTable Milestones { get; set; } = new DataTable();
        public DataTable Timelines { get; set; } = new DataTable();
        public DataTable Projects { get; set; } = new DataTable();

        public ManageMilestonesModel(DB_class db)
        {
            DB = db;
        }

        private bool IsAdmin => HttpContext.Session.GetString("UserRole") == "Admin";

        public IActionResult OnGet()
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");
            Milestones = DB.Milestones_GetAll();
            Timelines = DB.sqlCommand_getTimelines();
            Projects = DB.GetProjects();
            return Page();
        }

        public IActionResult OnPostCreate(string title, string status, DateTime? targetDate,
                                          string? description, int timelineId, int projectId)
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");
            int adminId = HttpContext.Session.GetInt32("UserID") ?? 0;
            DB.Milestones_Create(title, status, targetDate, description, adminId, timelineId, projectId);
            return RedirectToPage();
        }

        public IActionResult OnPostUpdate(int id, string title, string status,
                                          DateTime? targetDate, string? description)
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");
            DB.Milestones_Update(id, title, status, targetDate, description);
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");
            DB.Milestones_Delete(id);
            return RedirectToPage();
        }
    }
}