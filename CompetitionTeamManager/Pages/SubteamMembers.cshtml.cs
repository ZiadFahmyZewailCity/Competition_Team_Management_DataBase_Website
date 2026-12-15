using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;
using System;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class SubteamMembersModel : PageModel
    {
        private readonly DB_class _db;

        public DataTable SubteamDetails { get; set; } = new DataTable();
        public DataTable SubteamLeads { get; set; } = new DataTable();
        public DataTable Members { get; set; } = new DataTable();

        public int SubteamID { get; set; }
        public string PageMessage { get; set; } = "";
        public bool CanManageThisSubteam { get; set; } = false;

        public bool SubteamFound => SubteamDetails.Rows.Count > 0;

        public SubteamMembersModel(DB_class db)
        {
            _db = db;
        }

        public IActionResult OnGet(int subteamID)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            string role = HttpContext.Session.GetString("UserRole") ?? "Guest";

            if (!userID.HasValue || role == "Guest")
            {
                return RedirectToPage("/SignIn");
            }

            if (subteamID <= 0)
            {
                PageMessage = "Invalid Subteam ID.";
                return Page();
            }

            SubteamID = subteamID;
            SubteamDetails = _db.GetSubteamDetails(subteamID);

            if (!SubteamFound)
            {
                PageMessage = "Subteam not found.";
                return Page();
            }

            SubteamLeads = _db.GetSubteamLeads(subteamID);
            Members = _db.GetSubteamMembers(subteamID);

            // Check if the current user can jump to the Lead Management View for this subteam
            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                CanManageThisSubteam = true;
            }
            else if (role.Equals("Subteam Lead", StringComparison.OrdinalIgnoreCase) ||
                     role.Equals("SubteamLead", StringComparison.OrdinalIgnoreCase))
            {
                DataTable ledSubteams = _db.GetSubteamsForSubteamLead(userID.Value);
                foreach (DataRow row in ledSubteams.Rows)
                {
                    if (Convert.ToInt32(row["Subteam_ID"]) == subteamID)
                    {
                        CanManageThisSubteam = true;
                        break;
                    }
                }
            }

            return Page();
        }
    }
}