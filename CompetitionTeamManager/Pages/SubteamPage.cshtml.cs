using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class SubteamPageModel : PageModel
    {
        private readonly DB_class _db;

        public DataTable SubteamDetails { get; set; } = new DataTable();
        public DataTable SubteamLeads { get; set; } = new DataTable();
        public DataTable Members { get; set; } = new DataTable();
        public DataTable DiscussionPages { get; set; } = new DataTable();
        public DataTable Events { get; set; } = new DataTable();
        public DataTable Documents { get; set; } = new DataTable();

        public int SubteamID { get; set; }

        public string PageMessage { get; set; } = "";

        public bool SubteamFound
        {
            get { return SubteamDetails.Rows.Count > 0; }
        }

        public SubteamPageModel(DB_class db)
        {
            _db = db;
        }

        public IActionResult OnGet(int subteamID)
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            if (role == "Guest")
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
            DiscussionPages = _db.GetSubteamDiscussionPages(subteamID);
            Events = _db.GetSubteamUpcomingEvents(subteamID);
            Documents = _db.GetSubteamDocuments(subteamID);
        
            return Page();
        }
    }
}
