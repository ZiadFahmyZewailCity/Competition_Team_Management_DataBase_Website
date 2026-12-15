using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;
using System.Data;
using Microsoft.AspNetCore.Mvc;


namespace CompetitionTeamManager.Pages
{
    public class SubteamsModel : PageModel
    {
        private readonly DB_class _db;

        public DataTable Subteams { get; set; } = new DataTable();

        public SubteamsModel(DB_class db)
        {
            _db = db;
        }

        public IActionResult OnGet()
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            if (role == "Guest")
            {
                return RedirectToPage("/SignIn");
            }

            Subteams = _db.GetSubteamsForMemberView(); 
            return Page();
        }
    }
}
