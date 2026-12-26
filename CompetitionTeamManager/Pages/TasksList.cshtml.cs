using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace CompetitionTeamManager.Pages
{
    public class TasksListModel : PageModel
    {
        private readonly DB_class _db = new DB_class();

        public class SubteamTask
        {
            public int TaskID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Deliverables { get; set; } = string.Empty;
            public string AssignedTo { get; set; } = string.Empty;
            public string AssignedIds { get; set; } = string.Empty;
            public string Deadline { get; set; } = string.Empty;
            public int DueDay { get; set; }
            public int DueMonth { get; set; }
            public string Priority { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        public List<SubteamTask> SubteamTasks { get; set; } = new List<SubteamTask>();

        [BindProperty(SupportsGet = true)]
        public int SubteamId { get; set; } = 0;

        [BindProperty]
        public int EditTaskId { get; set; }

        [BindProperty]
        public string NewTitle { get; set; } = string.Empty;

        [BindProperty]
        public string NewDescription { get; set; } = string.Empty;

        [BindProperty]
        public string NewDeliverables { get; set; } = string.Empty;

        [BindProperty]
        public string NewPriority { get; set; } = "Medium";

        [BindProperty]
        public string NewStatus { get; set; } = "Pending";

        [BindProperty]
        public int DueDay { get; set; } = 30;

        [BindProperty]
        public int DueMonth { get; set; } = 12;

        [BindProperty]
        public int DueYear { get; set; } = DateTime.Now.Year;

        [BindProperty]
        public int ProjectId { get; set; } = 1;

        // مثال: "2,5"
        [BindProperty]
        public string AssignedMemberIds { get; set; } = string.Empty;

        [TempData]
        public string ErrorMessage { get; set; } = string.Empty;

        private static bool TryParseIds(string? raw, out List<int> ids)
        {
            ids = new List<int>();
            if (string.IsNullOrWhiteSpace(raw)) return true;

            foreach (var part in raw.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!int.TryParse(part, out int id) || id <= 0) return false;
                ids.Add(id);
            }
            ids = ids.Distinct().ToList();
            return true;
        }

        public bool IsLeadOrAdmin()
        {
            string? role = HttpContext.Session.GetString("UserRole");
            return role == "Subteam Lead" || role == "Admin";
        }

        public IActionResult OnGet()
        {
            if (!IsLeadOrAdmin())
            {
                string? role = HttpContext.Session.GetString("UserRole");
                return RedirectToPage(string.IsNullOrEmpty(role) || role == "Guest" ? "/Index" : "/Tasks");
            }

            if (SubteamId <= 0)
            {
                SubteamId = 1;
            }

            LoadSubteamTasks();
            return Page();
        }

        public IActionResult OnPostCreateTask()
        {
            if (!IsLeadOrAdmin())
            {
                ErrorMessage = "Unauthorized: Only Subteam Leads or Admins can create tasks.";
                return RedirectToPage(new { SubteamId });
            }

            if (string.IsNullOrWhiteSpace(NewTitle))
            {
                ErrorMessage = "Task title is required.";
                return RedirectToPage(new { SubteamId });
            }

            if (!TryParseIds(AssignedMemberIds, out var assigneeIds))
            {
                ErrorMessage = "Assignees must be member IDs separated by commas (e.g. 2,5).";
                return RedirectToPage(new { SubteamId });
            }

            try
            {
                int leadMemberId = HttpContext.Session.GetInt32("UserID") ?? 2;
                string priority = string.IsNullOrWhiteSpace(NewPriority) ? "Medium" : NewPriority;

                bool ok = _db.TasksList_CreateTask(
                    NewTitle, NewDescription, NewDeliverables, priority,
                    DueDay, DueMonth, DateTime.Now.Year, ProjectId, SubteamId, leadMemberId, assigneeIds
                );

                if (!ok) ErrorMessage = "Task was not created. Check that the project and member IDs exist.";
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error creating task: " + ex.Message;
            }

            return RedirectToPage(new { SubteamId });
        }

        public IActionResult OnPostEditTask()
        {
            if (!IsLeadOrAdmin())
            {
                ErrorMessage = "Unauthorized: Only Subteam Leads or Admins can edit tasks.";
                return RedirectToPage(new { SubteamId });
            }

            if (EditTaskId <= 0 || string.IsNullOrWhiteSpace(NewTitle))
            {
                ErrorMessage = "Valid Task ID and Title are required to edit a task.";
                return RedirectToPage(new { SubteamId });
            }

            if (!TryParseIds(AssignedMemberIds, out var assigneeIds))
            {
                ErrorMessage = "Assignees must be member IDs separated by commas (e.g. 2,5).";
                return RedirectToPage(new { SubteamId });
            }

            try
            {
                string priority = string.IsNullOrWhiteSpace(NewPriority) ? "Medium" : NewPriority;
                string status = string.IsNullOrWhiteSpace(NewStatus) ? "Pending" : NewStatus;
                int year = DueYear <= 0 ? DateTime.Now.Year : DueYear;

                bool ok = _db.TasksList_UpdateTask(
                    EditTaskId, NewTitle, NewDescription, NewDeliverables,
                    priority, status, DueDay, DueMonth, year, assigneeIds
                );

                if (!ok) ErrorMessage = "Task was not updated. Check that the member IDs exist.";
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error updating task: " + ex.Message;
            }

            return RedirectToPage(new { SubteamId });
        }

        public IActionResult OnPostDeleteTask(int taskId)
        {
            if (!IsLeadOrAdmin())
            {
                ErrorMessage = "Unauthorized: Only Subteam Leads or Admins can delete tasks.";
                return RedirectToPage(new { SubteamId });
            }

            try
            {
                bool ok = _db.TasksList_DeleteTask(taskId);
                if (!ok) ErrorMessage = "Task could not be deleted.";
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error deleting task: " + ex.Message;
            }

            return RedirectToPage(new { SubteamId });
        }

        private void LoadSubteamTasks()
        {
            SubteamTasks.Clear();
            try
            {
                DataTable dt = _db.TasksList_GetBySubteam(SubteamId);
                foreach (DataRow row in dt.Rows)
                {
                    int dueDay = row["T_Due_Date_Day"] == DBNull.Value ? 1 : Convert.ToInt32(row["T_Due_Date_Day"]);
                    int dueMonth = row["T_Due_Date_Month"] == DBNull.Value ? 1 : Convert.ToInt32(row["T_Due_Date_Month"]);

                    string day = row["T_Due_Date_Day"] == DBNull.Value ? "--" : dueDay.ToString();
                    string month = row["T_Due_Date_Month"] == DBNull.Value ? "--" : dueMonth.ToString();

                    SubteamTasks.Add(new SubteamTask
                    {
                        TaskID = Convert.ToInt32(row["Task_ID"]),
                        Title = row["Task_Title"].ToString() ?? "",
                        Description = row["Task_Description"]?.ToString() ?? "",
                        Deliverables = row["Task_Deliverables"]?.ToString() ?? "",
                        AssignedTo = row["AssignedTo"].ToString() ?? "Unassigned",
                        AssignedIds = row["AssignedIds"]?.ToString() ?? "",
                        DueDay = dueDay,
                        DueMonth = dueMonth,
                        Deadline = (day == "--" && month == "--") ? "N/A" : $"{day}/{month}",
                        Priority = row["Task_Priority"]?.ToString() ?? "Medium",
                        Status = row["Task_Status"]?.ToString() ?? "Pending"
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error loading subteam tasks: " + ex.Message;
            }
        }
    }
}
