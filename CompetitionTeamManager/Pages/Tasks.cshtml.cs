using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace CompetitionTeamManager.Pages
{
	public class TasksModel : PageModel
	{
		public class MemberTask
		{
			public int TaskID { get; set; }
			public string Title { get; set; }
			public string ProjectName { get; set; }
			public string Deadline { get; set; }
			public string Priority { get; set; }
			public string Status { get; set; } 
		}

		public List<MemberTask> MyTasks { get; set; }

		public void OnGet()
		{
			MyTasks = new List<MemberTask>
			{
				new MemberTask
				{
					TaskID = 1,
					Title = "Design Database ERD",
					ProjectName = "Autonomous Rover",
					Deadline = "2026-12-10",
					Priority = "High",
					Status = "Completed"
				},
				new MemberTask
				{
					TaskID = 2,
					Title = "Build Razor Pages UI",
					ProjectName = "Team Management System",
					Deadline = "2026-12-15",
					Priority = "High",
					Status = "In Progress"
				},
				new MemberTask
				{
					TaskID = 3,
					Title = "Write SQL Stored Procedures",
					ProjectName = "Team Management System",
					Deadline = "2026-12-18",
					Priority = "Medium",
					Status = "Pending"
				},
				new MemberTask
				{
					TaskID = 4,
					Title = "Prepare Phase 1 Presentation",
					ProjectName = "Autonomous Rover",
					Deadline = "2026-12-22",
					Priority = "Low",
					Status = "Pending"
				}
			};
		}
	}
}