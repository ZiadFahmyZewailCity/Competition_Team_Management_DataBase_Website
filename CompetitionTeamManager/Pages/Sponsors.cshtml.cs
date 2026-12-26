using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class SponsorsModel : PageModel
    {
        private DB_class DB;
        public DataTable Sponsors { get; set; } = new DataTable();

        public SponsorsModel(DB_class db)
        {
            DB = db;
        }

        public void OnGet()
        {
            Sponsors = DB.GetSponsors();
        }
    }
}