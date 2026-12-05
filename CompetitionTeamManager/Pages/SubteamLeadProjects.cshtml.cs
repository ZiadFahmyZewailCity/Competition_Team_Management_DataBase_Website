using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;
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


        public SubteamLeadProjectsModel(DB_class db)
        {
            _db = db;
        }


        // Load Page

        public void OnGet()
        {
            int? memberID = HttpContext.Session.GetInt32("UserID");

            if (memberID.HasValue)
            {
                LoadPageData(memberID.Value);
            }
            else
            {
                PageMessage = "Please sign in first.";
            }
        }


        // Add Project

        public IActionResult OnPostAddProject()
        {
            int? memberID = HttpContext.Session.GetInt32("UserID");

            if (!memberID.HasValue)
            {
                PageMessage = "Please sign in first.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(ProjectName) ||
    ProjectName.Trim().Length > 150 ||
    SelectedSubteamID <= 0 ||
    StartDay < 1 || StartDay > 31 ||
    StartMonth < 1 || StartMonth > 12 ||
    (StartYear < 2000 || StartYear > 9999) ||
    (ProjectStatus != "Planning" &&
     ProjectStatus != "In Progress" &&
     ProjectStatus != "Completed"))
            {
                PageMessage = "Please enter valid project information.";
                LoadPageData(memberID.Value);
                return Page();
            }

            if (StartDay > DateTime.DaysInMonth(StartYear, StartMonth))
            {
                PageMessage = "Invalid start date.";
                LoadPageData(memberID.Value);
                return Page();
            }

            bool added = _db.AddProjectForSubteamLead(
                memberID.Value,
                SelectedSubteamID,
                ProjectName.Trim(),
                ProjectStatus,
                StartDay,
                StartMonth,
                StartYear,
                IsVisible
            );

            if (added)
            {
                return RedirectToPage();
            }

            PageMessage = "Project could not be added. Check your Subteam permissions.";
            LoadPageData(memberID.Value);

            return Page();
        }

        // Edit Project

        public IActionResult OnPostEditProject()
        {
            int? memberID = HttpContext.Session.GetInt32("UserID");

            if (!memberID.HasValue)
            {
                PageMessage = "Please sign in first.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(EditProjectName) ||
      EditProjectName.Trim().Length > 150 ||
      EditProjectID <= 0 ||
      EditSubteamID <= 0 ||
      (EditStartYear < 2000 || EditStartYear > 9999) ||
      EditStartMonth < 1 ||
      EditStartMonth > 12 ||
      EditStartDay < 1 ||
      EditStartDay > 31)
            {
                PageMessage = "Please enter valid project information.";
                LoadPageData(memberID.Value);
                return Page();
            }

            if (EditStartDay >
                DateTime.DaysInMonth(EditStartYear, EditStartMonth))
            {
                PageMessage = "Invalid start date.";
                LoadPageData(memberID.Value);
                return Page();
            }

            if (EditProjectStatus != "Planning" &&
                EditProjectStatus != "In Progress" &&
                EditProjectStatus != "Completed")
            {
                PageMessage = "Invalid project status.";
                LoadPageData(memberID.Value);
                return Page();
            }

            bool updated = _db.UpdateProjectForSubteamLead(
                memberID.Value,
                EditSubteamID,
                EditProjectID,
                EditProjectName.Trim(),// avoid spaces
                EditProjectStatus,
                EditStartDay,
                EditStartMonth,
                EditStartYear,
                EditIsVisible
            );

            if (updated)
            {
                return RedirectToPage();
            }

            PageMessage = "Project could not be updated. Check your permissions.";
            LoadPageData(memberID.Value);

            return Page();
        }


        // Remove Project from Subteam

        public IActionResult OnPostRemoveProject(
            int RemoveProjectID,
            int RemoveSubteamID)
        {
            int? memberID = HttpContext.Session.GetInt32("UserID");

            if (!memberID.HasValue)
            {
                PageMessage = "Please sign in first.";
                return Page();
            }

            if (RemoveProjectID <= 0 || RemoveSubteamID <= 0)
            {
                PageMessage = "Invalid project information.";
                LoadPageData(memberID.Value);
                return Page();
            }

            bool removed = _db.RemoveProjectFromSubteamForLead(
                memberID.Value,
                RemoveSubteamID,
                RemoveProjectID
            );

            if (removed)
            {
                return RedirectToPage();
            }

            PageMessage =
                "Project could not be removed. It may be the last Subteam assigned to this project, or you may not have permission.";

            LoadPageData(memberID.Value);

            return Page();
        }


        // Load Projects and Subteams

        private void LoadPageData(int memberID)
        {
            Projects = _db.GetProjectsForSubteamLead(memberID);

            Subteams = _db.GetSubteamsForSubteamLead(memberID);
        }
    }
}