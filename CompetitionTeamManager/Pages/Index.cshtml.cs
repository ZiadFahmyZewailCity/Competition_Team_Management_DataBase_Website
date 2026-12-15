using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DB_class _db;

        public IndexModel(DB_class db)
        {
            _db = db;
        }

        public DataRow? Team { get; set; }

        public void OnGet()
        {
            DataTable dt = _db.Welcome_GetTeamInfo();
            if (dt.Rows.Count > 0)
            {
                Team = dt.Rows[0];
            }
        }
    }
}