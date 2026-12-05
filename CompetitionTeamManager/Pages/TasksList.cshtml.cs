using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Data;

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
            public string Deadline { get; set; } = string.Empty;
            public string Priority { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        public List<SubteamTask> SubteamTasks { get; set; } = new List<SubteamTask>();

        [BindProperty(SupportsGet = true)]
        public int SubteamId { get; set; } = 1;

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

        [BindProperty]
        public int AssignedMemberId { get; set; } = 2;

        [TempData]
        public string ErrorMessage { get; set; } = string.Empty;

        public bool IsLeadOrAdmin()
        {
            string? role = HttpContext.Session.GetString("UserRole");
            return role == "Subteam Lead" || role == "Admin";
        }

        public void OnGet()
        {
            LoadSubteamTasks();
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

            try
            {
                int leadMemberId = HttpContext.Session.GetInt32("UserID") ?? 2;
                string priority = string.IsNullOrWhiteSpace(NewPriority) ? "Medium" : NewPriority;
                int year = DueYear <= 0 ? DateTime.Now.Year : DueYear;

                _db.TasksList_CreateTask(
                    NewTitle, NewDescription, NewDeliverables, priority,
                    DueDay, DueMonth, year, ProjectId, SubteamId, leadMemberId, AssignedMemberId
                );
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

            try
            {
                string priority = string.IsNullOrWhiteSpace(NewPriority) ? "Medium" : NewPriority;
                string status = string.IsNullOrWhiteSpace(NewStatus) ? "Pending" : NewStatus;
                int year = DueYear <= 0 ? DateTime.Now.Year : DueYear;

                _db.TasksList_UpdateTask(
                    EditTaskId, NewTitle, NewDescription, NewDeliverables,
                    priority, status, DueDay, DueMonth, year, AssignedMemberId
                );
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
                _db.TasksList_DeleteTask(taskId);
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
                    string day = row["T_Due_Date_Day"] == DBNull.Value ? "--" : row["T_Due_Date_Day"].ToString()!;
                    string month = row["T_Due_Date_Month"] == DBNull.Value ? "--" : row["T_Due_Date_Month"].ToString()!;
                    string year = row["T_Due_Date_Year"] == DBNull.Value ? "" : $"/{row["T_Due_Date_Year"]}";

                    SubteamTasks.Add(new SubteamTask
                    {
                        TaskID = Convert.ToInt32(row["Task_ID"]),
                        Title = row["Task_Title"].ToString() ?? "",
                        Description = row["Task_Description"]?.ToString() ?? "",
                        Deliverables = row["Task_Deliverables"]?.ToString() ?? "",
                        AssignedTo = row["AssignedTo"].ToString() ?? "Unassigned",
                        Deadline = (day == "--" && month == "--") ? "N/A" : $"{day}/{month}{year}",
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