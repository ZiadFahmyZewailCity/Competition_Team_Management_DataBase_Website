using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class SubteamPeopleModel : PageModel
    {
        private readonly DB_class _db = new DB_class();

        public class Member
        {
            public int UserID { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Major { get; set; } = string.Empty;
            public string TeamJoinDate { get; set; } = string.Empty;
            public bool IsActive { get; set; }
        }

        // Kept property name "Members" so existing SubteamPeople.cshtml markup works without breaking
        public List<Member> Members { get; set; } = new List<Member>();

        [BindProperty(SupportsGet = true)]
        public int SubteamId { get; set; } = 1;

        [BindProperty]
        public int MemberIdInput { get; set; }

        [TempData]
        public string ErrorMessage { get; set; } = string.Empty;

        public bool IsAdmin => HttpContext.Session.GetString("UserRole") == "Admin";

        public void OnGet()
        {
            LoadSubteamLeads();
        }

        // Add or Edit Subteam Lead (Admin only)
        public IActionResult OnPostAddMember()
        {
            if (!IsAdmin)
            {
                ErrorMessage = "Unauthorized: Only Admins can assign or edit Subteam Leads.";
                return RedirectToPage(new { SubteamId });
            }

            if (MemberIdInput <= 0)
            {
                ErrorMessage = "Please enter a valid Member ID.";
                return RedirectToPage(new { SubteamId });
            }

            try
            {
                bool saved = _db.Subteam_AssignOrEditLead(SubteamId, MemberIdInput);
                if (!saved)
                {
                    ErrorMessage = "Member ID does not exist in the system.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error assigning Subteam Lead: " + ex.Message;
            }

            return RedirectToPage(new { SubteamId });
        }

        // Remove Subteam Lead (Admin only)
        public IActionResult OnPostRemoveMember(int memberId)
        {
            if (!IsAdmin)
            {
                ErrorMessage = "Unauthorized: Only Admins can remove Subteam Leads.";
                return RedirectToPage(new { SubteamId });
            }

            try
            {
                _db.Subteam_RemoveLead(SubteamId, memberId);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error removing Subteam Lead: " + ex.Message;
            }

            return RedirectToPage(new { SubteamId });
        }

        private void LoadSubteamLeads()
        {
            Members.Clear();
            try
            {
                DataTable dt = _db.Subteam_GetLeads(SubteamId);
                foreach (DataRow row in dt.Rows)
                {
                    Members.Add(new Member
                    {
                        UserID = Convert.ToInt32(row["UserID"]),
                        Name = row["FullName"].ToString() ?? "",
                        Email = row["Email"].ToString() ?? "",
                        Major = row["Major"].ToString() ?? "",
                        TeamJoinDate = row["Team_join_date"] == DBNull.Value
                            ? "N/A"
                            : Convert.ToDateTime(row["Team_join_date"]).ToString("yyyy-MM-dd"),
                        IsActive = Convert.ToBoolean(row["IsActive"])
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error loading subteam leads: " + ex.Message;
            }
        }
    }
}