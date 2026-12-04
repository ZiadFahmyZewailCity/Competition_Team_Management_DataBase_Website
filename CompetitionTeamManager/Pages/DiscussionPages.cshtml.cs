using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class DiscussionPagesModel : PageModel
    {
        private readonly DB_class DB;

        // Tables for the information this page uses
        public DataTable DiscussionPages { get; set; } = new DataTable();
        public DataTable Subteams { get; set; } = new DataTable();

        // Logged-in user session info
        // Defaults to Guest
        public string Role { get; set; } = "Guest";
        // Defaults to zero
        public int UserId { get; set; } = 0;

        // Properties the user adds/updates on a discussion page
        // Must be bound so form inputs reach the backend when OnPostCreate and OnPostEdit are called
        [BindProperty] public int TargetPageId { get; set; }
        [BindProperty] public string Title { get; set; } = "";
        [BindProperty] public string Topic { get; set; } = "";
        [BindProperty] public List<int> SelectedSubteamIds { get; set; } = new List<int>();

        // Constructor for database class
        public DiscussionPagesModel(DB_class db)
        {
            DB = db;
        }

        // Check User Role
        // Check User Id
        // Retrieve all Discussion Pages and Subteams
        public IActionResult OnGet()
        {
            // ****** FOR TESTING ONLY REMOVE BEFORE MERGE
            string? testRole = Request.Query["role"];
            if (!string.IsNullOrEmpty(testRole))
            {
                HttpContext.Session.SetString("UserRole", testRole);
            }
            string? testUserId = Request.Query["userId"];
            if (int.TryParse(testUserId, out int parsedUserId))
            {
                HttpContext.Session.SetInt32("UserID", parsedUserId);
            }

            // Check User role (Defaults to Guest)
            Role = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                Role = sessionRole;
            }

            // If Guest redirect as Guests should never have access to discussions
            if (Role == "Guest")
            {
                return RedirectToPage("/Index");
            }

            // Check UserId
            var sessionUserId = HttpContext.Session.GetInt32("UserID");
            if (sessionUserId.HasValue)
            {
                UserId = sessionUserId.Value;
            }

            DiscussionPages = DB.sqlCommand_getDiscussionPages();
            Subteams = DB.sqlCommand_getAllSubteams();

            return Page();
        }

        // Check User Role
        // Check Title, Topic, and Subteam selection are valid (Not Empty)
        // Add discussion page and subteam links to database
        public IActionResult OnPostCreate()
        {
            // Check User role (Defaults to Guest)
            Role = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                Role = sessionRole;
            }

            // If Guest redirect
            if (Role == "Guest")
            {
                return RedirectToPage("/Index");
            }

            // Check Title and Topic not empty
            if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Topic))
            {
                TempData["ErrorMessage"] = "Both Title and Topic are required to create a discussion page.";
                return RedirectToPage();
            }

            // Check at least one subteam is selected
            if (SelectedSubteamIds == null || SelectedSubteamIds.Count == 0)
            {
                TempData["ErrorMessage"] = "Please select at least one subteam to associate with this discussion page.";
                return RedirectToPage();
            }

            // Check User ID
            int currentUserId = HttpContext.Session.GetInt32("UserID") ?? 0;
            int? creatorId = currentUserId > 0 ? currentUserId : null;

            DB.sqlCommand_createDiscussionPage(Title.Trim(), Topic.Trim(), creatorId, SelectedSubteamIds);
            return RedirectToPage();
        }

        // Check user type
        // Check user is creator or admin
        // Update discussion page
        public IActionResult OnPostEdit()
        {
            // Check User role (Defaults to Guest)
            Role = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                Role = sessionRole;
            }

            // If Guest redirect
            if (Role == "Guest")
            {
                return RedirectToPage("/Index");
            }

            // Check Title and Topic not empty
            if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Topic))
            {
                TempData["ErrorMessage"] = "Title and Topic cannot be empty.";
                return RedirectToPage();
            }

            // Get user ID, 0 if null
            int currentUserId = HttpContext.Session.GetInt32("UserID") ?? 0;

            DataTable existingPage = DB.sqlCommand_getDiscussionPageById(TargetPageId);
            if (existingPage.Rows.Count == 0)
            {
                return RedirectToPage();
            }

            // Either belongs to creator or is Admin
            int creatorId = existingPage.Rows[0]["User_ID"] != DBNull.Value
                ? Convert.ToInt32(existingPage.Rows[0]["User_ID"])
                : 0;

            if (Role != "Admin" && (currentUserId <= 0 || creatorId != currentUserId))
            {
                TempData["ErrorMessage"] = "Only Admins or the discussion creator can edit this page.";
                return RedirectToPage();
            }

            DB.sqlCommand_updateDiscussionPage(TargetPageId, Title.Trim(), Topic.Trim());
            return RedirectToPage();
        }

        // Check user type
        // Check user is creator or admin
        // Delete discussion page
        public IActionResult OnPostDelete(int id)
        {
            // Check User role (Defaults to Guest)
            Role = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                Role = sessionRole;
            }

            // If Guest redirect
            if (Role == "Guest")
            {
                return RedirectToPage("/Index");
            }

            // Get user ID, 0 if null
            int currentUserId = HttpContext.Session.GetInt32("UserID") ?? 0;

            DataTable existingPage = DB.sqlCommand_getDiscussionPageById(id);
            if (existingPage.Rows.Count == 0)
            {
                return RedirectToPage();
            }

            // Either belongs to creator or is Admin
            int creatorId = existingPage.Rows[0]["User_ID"] != DBNull.Value
                ? Convert.ToInt32(existingPage.Rows[0]["User_ID"])
                : 0;

            if (Role != "Admin" && (currentUserId <= 0 || creatorId != currentUserId))
            {
                TempData["ErrorMessage"] = "Only Admins or the discussion creator can delete this page.";
                return RedirectToPage();
            }

            DB.sqlCommand_deleteDiscussionPage(id);
            return RedirectToPage();
        }
    }
}