using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class TeamMembersModel : PageModel
    {
        private DB_class DB;
        public DataTable Members { get; set; } = new DataTable();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string SearchBy { get; set; } = "name";

        public TeamMembersModel(DB_class db)
        {
            DB = db;
        }

        public void OnGet()
        {
            Members = DB.GetTeamMembers(SearchTerm, SearchBy);
        }
    }
}