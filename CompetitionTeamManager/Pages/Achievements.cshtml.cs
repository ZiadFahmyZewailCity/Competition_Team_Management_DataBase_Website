using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class AchievementsModel : PageModel
    {
        private readonly DB_class _db;

        public AchievementsModel(DB_class db)
        {
            _db = db;
        }

        public DataTable Achievements { get; set; } = new DataTable();

        public void OnGet()
        {
            Achievements = _db.Achievements_GetPublic(new DateTime(2000, 1, 1), new DateTime(2100, 1, 1));
        }
    }
}