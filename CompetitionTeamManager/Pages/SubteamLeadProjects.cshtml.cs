using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;
using System;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class SubteamLeadProjectsModel : PageModel
    {
        private readonly DB_class _db;

        public DataTable Projects { get; set; } = new DataTable();

        public DataTable Subteams { get; set; } = new DataTable();
        
        public string? PageMessage { get; set; }


        // Add Project Properties

        [BindProperty]
        public string ProjectName { get; set; } = "";

        [BindProperty]
        public string ProjectStatus { get; set; } = "Planning";

        [BindProperty]
        public int StartDay { get; set; }

        [BindProperty]
        public int StartMonth { get; set; }

        [BindProperty]
        public int StartYear { get; set; }

        [BindProperty]
        public bool IsVisible { get; set; } = true;

        [BindProperty]
        public int SelectedSubteamID { get; set; }

        // Add Project End Date
        [BindProperty]
        public int EndDay { get; set; }
        [BindProperty]
        public int EndMonth { get; set; }
        [BindProperty]
        public int EndYear { get; set; }

       


        // Edit Project Properties

        [BindProperty]
        public int EditProjectID { get; set; }

        [BindProperty]
        public int EditSubteamID { get; set; }

        [BindProperty]
        public string EditProjectName { get; set; } = "";

        [BindProperty]
        public string EditProjectStatus { get; set; } = "Planning";

        [BindProperty]
        public int EditStartDay { get; set; }

        [BindProperty]
        public int EditStartMonth { get; set; }

        [BindProperty]
        public int EditStartYear { get; set; }

        [BindProperty]
        public bool EditIsVisible { get; set; }

        // Edit Project End Date
        [BindProperty]
        public int EditEndDay { get; set; }
        [BindProperty]
        public int EditEndMonth { get; set; }
        [BindProperty]
        public int EditEndYear { get; set; }
        


        public SubteamLeadProjectsModel(DB_class db)
        {
            _db = db;
        }


        // Load Page

        public void OnGet()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (!userID.HasValue || string.IsNullOrEmpty(role))
            {
                PageMessage = "Please sign in first.";
                return;
            }

            if (!IsAuthorizedRole(role))
            {
                PageMessage = "You do not have permission to manage projects.";
                return;
            }

            LoadPageData(userID.Value, role);
        }


        // Add Project


       

        public IActionResult OnPostAddProject()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (!userID.HasValue || string.IsNullOrEmpty(role))
            {
                PageMessage = "Please sign in first.";
                return Page();
            }

            if (!IsAuthorizedRole(role))
            {
                PageMessage = "You do not have permission to add projects.";
                return Page();
            }

            LoadPageData(userID.Value, role);

            if (!CanManageSubteam(role, SelectedSubteamID))
            {
                PageMessage = "You do not have permission to add projects to this subteam.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(ProjectName) ||
                ProjectName.Trim().Length > 150 ||
                SelectedSubteamID <= 0 ||
                StartDay < 1 || StartDay > 31 ||
                StartMonth < 1 || StartMonth > 12 ||
                StartYear < 2000 || StartYear > 9999 ||
                EndDay < 1 || EndDay > 31 ||
                EndMonth < 1 || EndMonth > 12 ||
                EndYear < 2000 || EndYear > 9999 ||
                (ProjectStatus != "Planning" &&
                 ProjectStatus != "In Progress" &&
                 ProjectStatus != "Completed"))
            {
                PageMessage = "Please enter valid project information.";
                return Page();
            }

            if (StartDay > DateTime.DaysInMonth(StartYear, StartMonth))
            {
                PageMessage = "Invalid start date.";
                return Page();
            }

            if (EndDay > DateTime.DaysInMonth(EndYear, EndMonth))
            {
                PageMessage = "Invalid end date.";
                return Page();
            }

            DateTime startDate = new DateTime(StartYear, StartMonth, StartDay);
            DateTime endDate = new DateTime(EndYear, EndMonth, EndDay);

            if (endDate < startDate)
            {
                PageMessage = "End date cannot be before start date.";
                return Page();
            }

            bool added = _db.AddProject(
                SelectedSubteamID,
                ProjectName.Trim(),
                ProjectStatus,
                StartDay,
                StartMonth,
                StartYear,
                EndDay,
                EndMonth,
                EndYear,
                IsVisible
            );

            if (added)
            {
                return RedirectToPage();
            }

            PageMessage = "Project could not be added.";
            return Page();
        }




        // Edit Project

        public IActionResult OnPostEditProject()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (!userID.HasValue || string.IsNullOrEmpty(role))
            {
                PageMessage = "Please sign in first.";
                return Page();
            }

            if (!IsAuthorizedRole(role))
            {
                PageMessage = "You do not have permission to edit projects.";
                return Page();
            }

            LoadPageData(userID.Value, role);

            if (!CanManageSubteam(role, EditSubteamID))
            {
                PageMessage = "You do not have permission to edit projects in this subteam.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(EditProjectName) ||
                EditProjectName.Trim().Length > 150 ||
                EditProjectID <= 0 ||
                EditSubteamID <= 0 ||
                EditStartYear < 2000 || EditStartYear > 9999 ||
                EditStartMonth < 1 || EditStartMonth > 12 ||
                EditStartDay < 1 || EditStartDay > 31 ||
                EditEndYear < 2000 || EditEndYear > 9999 ||
                EditEndMonth < 1 || EditEndMonth > 12 ||
                EditEndDay < 1 || EditEndDay > 31)
            {
                PageMessage = "Please enter valid project information.";
                return Page();
            }

            if (EditStartDay > DateTime.DaysInMonth(EditStartYear, EditStartMonth))
            {
                PageMessage = "Invalid start date.";
                return Page();
            }

            if (EditEndDay > DateTime.DaysInMonth(EditEndYear, EditEndMonth))
            {
                PageMessage = "Invalid end date.";
                return Page();
            }

            DateTime startDate = new DateTime(EditStartYear, EditStartMonth, EditStartDay);
            DateTime endDate = new DateTime(EditEndYear, EditEndMonth, EditEndDay);

            if (endDate < startDate)
            {
                PageMessage = "End date cannot be before start date.";
                return Page();
            }

            if (EditProjectStatus != "Planning" &&
                EditProjectStatus != "In Progress" &&
                EditProjectStatus != "Completed")
            {
                PageMessage = "Invalid project status.";
                return Page();
            }

            bool updated = _db.UpdateProject(
                EditSubteamID,
                EditProjectID,
                EditProjectName.Trim(),
                EditProjectStatus,
                EditStartDay,
                EditStartMonth,
                EditStartYear,
                EditEndDay,
                EditEndMonth,
                EditEndYear,
                EditIsVisible
            );

            if (updated)
            {
                return RedirectToPage();
            }

            PageMessage = "Project could not be updated.";
            return Page();
        }


        // Remove Project from Subteam

        public IActionResult OnPostRemoveProject(
            int RemoveProjectID,
            int RemoveSubteamID)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (!userID.HasValue || string.IsNullOrEmpty(role))
            {
                PageMessage = "Please sign in first.";
                return Page();
            }

            if (!IsAuthorizedRole(role))
            {
                PageMessage = "You do not have permission to remove projects.";
                return Page();
            }

            LoadPageData(userID.Value, role);

            if (!CanManageSubteam(role, RemoveSubteamID))
            {
                PageMessage = "You do not have permission to remove projects from this subteam.";
                return Page();
            }

            if (RemoveProjectID <= 0 || RemoveSubteamID <= 0)
            {
                PageMessage = "Invalid project information.";
                return Page();
            }

            bool removed = _db.RemoveProjectFromSubteam(
                RemoveSubteamID,
                RemoveProjectID
            );

            if (removed)
            {
                return RedirectToPage();
            }

            PageMessage =
                "Project could not be removed. It may be the last Subteam assigned to this project.";

            return Page();
        }


        // Delete the entire project (Admin only)

        public IActionResult OnPostDeleteProject(int projectId)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            // Check whether the user is signed in
            if (!userID.HasValue || string.IsNullOrEmpty(role))
            {
                return RedirectToPage();
            }

            // Only Admins can delete entire projects
            if (!role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            if (projectId <= 0)
            {
                PageMessage = "Invalid project information.";
                LoadPageData(userID.Value, role);
                return Page();
            }

            // Delete the project and its dependent records
            bool deleted = _db.DeleteProject(projectId);

            if (deleted)
            {
                return RedirectToPage();
            }

            LoadPageData(userID.Value, role);
            PageMessage = "Project could not be deleted.";

            return Page();
        }


        // Role & Subteam Permission Helpers

        private bool IsAuthorizedRole(string role)
        {
            return role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                   role.Equals("SubteamLead", StringComparison.OrdinalIgnoreCase) ||
                   role.Equals("Subteam Lead", StringComparison.OrdinalIgnoreCase);
        }

        private bool CanManageSubteam(string role, int subteamID)
        {
            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            foreach (DataRow row in Subteams.Rows)
            {
                if (Convert.ToInt32(row["Subteam_ID"]) == subteamID)
                {
                    return true;
                }
            }

            return false;
        }


        // Load Projects and Subteams

        private void LoadPageData(int userID, string role)
        {
            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                Projects = _db.GetAllProjectsForManagement();
                Subteams = _db.GetAllSubteams();
            }
            else
            {
                Projects = _db.GetProjectsForSubteamLead(userID);
                Subteams = _db.GetSubteamsForSubteamLead(userID);
            }
        }
    }
}