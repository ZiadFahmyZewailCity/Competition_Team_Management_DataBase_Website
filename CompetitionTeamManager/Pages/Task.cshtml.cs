using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace CompetitionTeamManager.Pages
{
    public class TaskModel : PageModel
    {
        public class TaskDetail
        {
            public int TaskID { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string ProjectName { get; set; }
            public string SubteamName { get; set; }
            public string AssignedBy { get; set; }
            public string Deadline { get; set; }
            public string Priority { get; set; }
            public string Status { get; set; }
        }

        public class SubmissionItem
        {
            public string FileName { get; set; }
            public string SubmittedDate { get; set; }
            public string Feedback { get; set; }
        }

        public class HelpRequestItem
        {
            public string Topic { get; set; }
            public string Date { get; set; }
            public string Status { get; set; }
        }

        public TaskDetail CurrentTask { get; set; }
        public List<SubmissionItem> Submissions { get; set; }
        public List<HelpRequestItem> HelpRequests { get; set; }

        public void OnGet(int id = 2)
        {
            var allTasks = new List<TaskDetail>
            {
                new TaskDetail
                {
                    TaskID = 1,
                    Title = "Design Database ERD",
                    Description = "Create the complete Entity-Relationship Diagram covering Users, Admins, Members, Subteams, Projects, and Tasks with all primary and foreign keys.",
                    ProjectName = "Autonomous Rover",
                    SubteamName = "Software & Systems",
                    AssignedBy = "Ziad Fahmy",
                    Deadline = "2026-12-10",
                    Priority = "High",
                    Status = "Completed"
                },
                new TaskDetail
                {
                    TaskID = 2,
                    Title = "Build Razor Pages UI",
                    Description = "Develop the frontend Razor Pages (.cshtml and .cshtml.cs) for Subteam People, Member Tasks, Task Details, and Subteam Lead Task List.",
                    ProjectName = "Team Management System",
                    SubteamName = "Web Development",
                    AssignedBy = "Ziad Fahmy",
                    Deadline = "2026-12-15",
                    Priority = "High",
                    Status = "In Progress"
                },
                new TaskDetail
                {
                    TaskID = 3,
                    Title = "Write SQL Stored Procedures",
                    Description = "Implement SQL queries and stored procedures for filtering tasks by subteam and updating member statuses.",
                    ProjectName = "Team Management System",
                    SubteamName = "Database",
                    AssignedBy = "Ziad Fahmy",
                    Deadline = "2026-12-18",
                    Priority = "Medium",
                    Status = "Pending"
                },
                new TaskDetail
                {
                    TaskID = 4,
                    Title = "Prepare Phase 1 Presentation",
                    Description = "Compile wireframes, database schema, and GUI screenshots into the final Phase 1 review presentation.",
                    ProjectName = "Autonomous Rover",
                    SubteamName = "Documentation",
                    AssignedBy = "Ziad Fahmy",
                    Deadline = "2026-12-22",
                    Priority = "Low",
                    Status = "Pending"
                }
            };

            CurrentTask = allTasks.FirstOrDefault(t => t.TaskID == id) ?? allTasks[1];

            Submissions = new List<SubmissionItem>
            {
                new SubmissionItem
                {
                    FileName = "Initial_Wireframes_v1.pdf",
                    SubmittedDate = "2026-12-02",
                    Feedback = "Good layout structure. Proceed with Razor implementation."
                }
            };

            HelpRequests = new List<HelpRequestItem>
            {
                new HelpRequestItem
                {
                    Topic = "Clarification on Subteam Lead permissions",
                    Date = "2026-12-03",
                    Status = "Resolved"
                }
            };
        }
    }
}