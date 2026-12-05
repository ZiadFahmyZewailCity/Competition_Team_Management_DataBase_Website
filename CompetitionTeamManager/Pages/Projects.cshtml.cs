
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class ProjectsModel : PageModel
    {
        private readonly DB_class _db;

        public DataTable Projects { get; set; } = new DataTable();

        public ProjectsModel(DB_class db)
        {
            _db = db;
        }

        public void OnGet()
        {
            Projects = _db.GetProjects();
        }
    }
}
