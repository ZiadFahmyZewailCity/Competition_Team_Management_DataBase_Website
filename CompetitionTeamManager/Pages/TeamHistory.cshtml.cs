using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class TeamHistoryModel : PageModel
    {
        private readonly DB_class _db;

        public TeamHistoryModel(DB_class db)
        {
            _db = db;
        }

        public DataTable Milestones { get; set; } = new DataTable();

        public void OnGet()
        {
            Milestones = _db.History_GetMilestones(new DateTime(2000, 1, 1), new DateTime(2100, 1, 1));
        }
    }
}