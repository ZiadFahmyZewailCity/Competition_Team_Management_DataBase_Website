using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;
using System;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class SubteamLeadMembersModel : PageModel
    {
        private readonly DB_class _db;

        public DataTable Subteams { get; set; } = new DataTable();
        public DataTable Members { get; set; } = new DataTable();
        public DataTable AvailableMembers { get; set; } = new DataTable();

        [BindProperty(SupportsGet = true)]
        public int SubteamID { get; set; }

        [BindProperty]
        public int SelectedMemberID { get; set; }

        public string SelectedSubteamName { get; set; } = "";
        public string? PageMessage { get; set; }

        public SubteamLeadMembersModel(DB_class db)
        {
            _db = db;
        }

        public IActionResult OnGet()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (!userID.HasValue || string.IsNullOrEmpty(role) || role == "Guest")
            {
                return RedirectToPage("/SignIn");
            }

            if (!IsAuthorizedRole(role))
            {
                PageMessage = "You do not have permission to manage subteam members.";
                return Page();
            }

            LoadPageData(userID.Value, role);
            return Page();
        }

        public IActionResult OnPostAddMember()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (!userID.HasValue || string.IsNullOrEmpty(role) || role == "Guest")
            {
                return RedirectToPage("/SignIn");
            }

            if (!IsAuthorizedRole(role))
            {
                PageMessage = "You do not have permission to add members.";
                return Page();
            }

            LoadManagedSubteams(userID.Value, role);

            if (!CanManageSubteam(role, SubteamID))
            {
                PageMessage = "You do not have permission to manage this subteam.";
                LoadPageData(userID.Value, role);
                return Page();
            }

            if (SelectedMemberID <= 0)
            {
                PageMessage = "Please select a valid member to add.";
                LoadPageData(userID.Value, role);
                return Page();
            }

            bool added = _db.AddMemberToSubteam(SubteamID, SelectedMemberID);
            if (added)
            {
                return RedirectToPage(new { subteamID = SubteamID });
            }

            PageMessage = "Member could not be added (they may already belong to this subteam).";
            LoadPageData(userID.Value, role);
            return Page();
        }

        public IActionResult OnPostRemoveMember(int removeMemberID, int removeSubteamID)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string? role = HttpContext.Session.GetString("UserRole");

            if (!userID.HasValue || string.IsNullOrEmpty(role) || role == "Guest")
            {
                return RedirectToPage("/SignIn");
            }

            if (!IsAuthorizedRole(role))
            {
                PageMessage = "You do not have permission to remove members.";
                return Page();
            }

            SubteamID = removeSubteamID;
            LoadManagedSubteams(userID.Value, role);

            if (!CanManageSubteam(role, removeSubteamID))
            {
                PageMessage = "You do not have permission to remove members from this subteam.";
                LoadPageData(userID.Value, role);
                return Page();
            }

            if (removeMemberID <= 0 || removeSubteamID <= 0)
            {
                PageMessage = "Invalid member or subteam selection.";
                LoadPageData(userID.Value, role);
                return Page();
            }

            bool removed = _db.RemoveMemberFromSubteam(removeSubteamID, removeMemberID);
            if (removed)
            {
                return RedirectToPage(new { subteamID = removeSubteamID });
            }

            PageMessage = "Member could not be removed from this subteam.";
            LoadPageData(userID.Value, role);
            return Page();
        }

        private bool IsAuthorizedRole(string role)
        {
            return role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                   role.Equals("SubteamLead", StringComparison.OrdinalIgnoreCase) ||
                   role.Equals("Subteam Lead", StringComparison.OrdinalIgnoreCase);
        }

        private void LoadManagedSubteams(int userID, string role)
        {
            Subteams = role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                ? _db.GetAllSubteams()
                : _db.GetSubteamsForSubteamLead(userID);
        }

        private bool CanManageSubteam(string role, int subteamID)
        {
            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return subteamID > 0;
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

        private void LoadPageData(int userID, string role)
        {
            LoadManagedSubteams(userID, role);

            if (Subteams.Rows.Count == 0)
            {
                PageMessage ??= "No subteams are assigned to you.";
                return;
            }

            // Default to the first managed subteam if none was passed in the query string
            if (SubteamID <= 0 || !CanManageSubteam(role, SubteamID))
            {
                SubteamID = Convert.ToInt32(Subteams.Rows[0]["Subteam_ID"]);
            }

            foreach (DataRow row in Subteams.Rows)
            {
                if (Convert.ToInt32(row["Subteam_ID"]) == SubteamID)
                {
                    SelectedSubteamName = row["Subteam_Name"].ToString() ?? "";
                    break;
                }
            }

            Members = _db.GetSubteamMembers(SubteamID);
            AvailableMembers = _db.GetAvailableMembersForSubteam(SubteamID);
        }
    }
}