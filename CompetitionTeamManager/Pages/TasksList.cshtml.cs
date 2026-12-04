using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace CompetitionTeamManager.Pages
{
    public class TasksListModel : PageModel
    {
        public class SubteamTask
        {
            public int TaskID { get; set; }
            public string Title { get; set; }
            public string AssignedTo { get; set; }
            public string ProjectName { get; set; }
            public string Deadline { get; set; }
            public string Priority { get; set; }
            public string Status { get; set; }
        }

        public List<SubteamTask> SubteamTasks { get; set; }
        public List<string> SubteamMembers { get; set; }

        public void OnGet()
        {
            SubteamMembers = new List<string>
            {
                "Ahmed Ali",
                "Sara Mohamed",
                "Omar Hassan",
                "Mariam Adel"
            };

            SubteamTasks = new List<SubteamTask>
            {
                new SubteamTask
                {
                    TaskID = 101,
                    Title = "Design Database ERD",
                    AssignedTo = "Ahmed Ali",
                    ProjectName = "Autonomous Rover",
                    Deadline = "2026-12-10",
                    Priority = "High",
                    Status = "Completed"
                },
                new SubteamTask
                {
                    TaskID = 102,
                    Title = "Build Razor Pages UI",
                    AssignedTo = "Mariam Adel",
                    ProjectName = "Team Management System",
                    Deadline = "2026-12-15",
                    Priority = "High",
                    Status = "In Progress"
                },
                new SubteamTask
                {
                    TaskID = 103,
                    Title = "Write SQL Stored Procedures",
                    AssignedTo = "Sara Mohamed",
                    ProjectName = "Team Management System",
                    Deadline = "2026-12-18",
                    Priority = "Medium",
                    Status = "Pending"
                },
                new SubteamTask
                {
                    TaskID = 104,
                    Title = "Test API Endpoints",
                    AssignedTo = "Omar Hassan",
                    ProjectName = "Autonomous Rover",
                    Deadline = "2026-12-20",
                    Priority = "Medium",
                    Status = "In Progress"
                },
                new SubteamTask
                {
                    TaskID = 105,
                    Title = "Prepare Phase 1 Presentation",
                    AssignedTo = "Ahmed Ali",
                    ProjectName = "Autonomous Rover",
                    Deadline = "2026-12-22",
                    Priority = "Low",
                    Status = "Pending"
                }
            };
        }
    }
}