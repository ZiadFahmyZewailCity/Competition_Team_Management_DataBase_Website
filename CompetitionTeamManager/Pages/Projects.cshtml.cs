using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;
using System;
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
            DataTable allProjects = _db.GetProjects();
            string? role = HttpContext.Session.GetString("UserRole");

            // Guests (or users not signed in) can only view public projects
            if (string.IsNullOrEmpty(role) ||
                role.Equals("Guest", StringComparison.OrdinalIgnoreCase))
            {
                DataTable visibleProjects = allProjects.Clone();

                foreach (DataRow row in allProjects.Rows)
                {
                    if (row["Project_IsVisible"] != DBNull.Value &&
                        Convert.ToBoolean(row["Project_IsVisible"]))
                    {
                        visibleProjects.ImportRow(row);
                    }
                }

                Projects = visibleProjects;
            }
            else
            {
                Projects = allProjects;
            }
        }
    }
}