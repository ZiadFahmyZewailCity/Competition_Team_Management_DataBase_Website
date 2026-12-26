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
    public class TasksModel : PageModel
    {
        private readonly DB_class _db = new DB_class();

        public class MemberTask
        {
            public int TaskID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string ProjectName { get; set; } = string.Empty;
            public string SubteamName { get; set; } = string.Empty;
            public string Deadline { get; set; } = string.Empty;
            public string Priority { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        public List<MemberTask> MyTasks { get; set; } = new List<MemberTask>();

        public int MemberId { get; set; }

        // ---------- Dashboard (Subteam Lead / Admin only) ----------
        public class SubteamProgress
        {
            public string SubteamName { get; set; } = string.Empty;
            public int Total { get; set; }
            public int Completed { get; set; }
            public int InProgress { get; set; }
            public int Pending { get; set; }
            public int Overdue { get; set; }
            public int Left => InProgress + Pending;
        }

        public bool ShowDashboard { get; set; }
        public bool IsAdmin { get; set; }
        public List<SubteamProgress> DashboardRows { get; set; } = new List<SubteamProgress>();

        public int DashTotal => DashboardRows.Sum(r => r.Total);
        public int DashCompleted => DashboardRows.Sum(r => r.Completed);
        public int DashInProgress => DashboardRows.Sum(r => r.InProgress);
        public int DashPending => DashboardRows.Sum(r => r.Pending);
        public int DashOverdue => DashboardRows.Sum(r => r.Overdue);
        public int DashLeft => DashInProgress + DashPending;
        public int DashPercentDone => DashTotal == 0 ? 0 : (int)Math.Round(100.0 * DashCompleted / DashTotal);

        [TempData]
        public string ErrorMessage { get; set; } = string.Empty;

        private int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserID") ?? 2;
        }

        public void OnGet()
        {
            MemberId = GetCurrentUserId();
            LoadMemberTasks();

            string role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            IsAdmin = role == "Admin";
            ShowDashboard = role == "Subteam Lead" || IsAdmin;
            if (ShowDashboard)
            {
                LoadDashboard();
            }
        }

        public IActionResult OnPostUpdateStatus(int taskId, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                ErrorMessage = "Status cannot be empty.";
                return RedirectToPage();
            }

            try
            {
                _db.Task_UpdateStatus(taskId, newStatus);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error updating status: " + ex.Message;
            }

            return RedirectToPage();
        }

        private void LoadDashboard()
        {
            DashboardRows.Clear();
            try
            {
                DataTable dt = _db.Tasks_GetDashboardStats(MemberId, IsAdmin);
                foreach (DataRow row in dt.Rows)
                {
                    DashboardRows.Add(new SubteamProgress
                    {
                        SubteamName = row["Subteam_Name"].ToString() ?? "",
                        Total = Convert.ToInt32(row["Total_Tasks"]),
                        Completed = Convert.ToInt32(row["Completed_Tasks"]),
                        InProgress = Convert.ToInt32(row["InProgress_Tasks"]),
                        Pending = Convert.ToInt32(row["Pending_Tasks"]),
                        Overdue = Convert.ToInt32(row["Overdue_Tasks"])
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error loading dashboard: " + ex.Message;
            }
        }

        private void LoadMemberTasks()
        {
            MyTasks.Clear();
            try
            {
                DataTable dt = _db.Tasks_GetByMember(MemberId);
                foreach (DataRow row in dt.Rows)
                {
                    string day = row["T_Due_Date_Day"] == DBNull.Value ? "--" : row["T_Due_Date_Day"].ToString()!;
                    string month = row["T_Due_Date_Month"] == DBNull.Value ? "--" : row["T_Due_Date_Month"].ToString()!;
                    string year = row["T_Due_Date_Year"] == DBNull.Value ? "" : $"/{row["T_Due_Date_Year"]}";

                    MyTasks.Add(new MemberTask
                    {
                        TaskID = Convert.ToInt32(row["Task_ID"]),
                        Title = row["Task_Title"].ToString() ?? "",
                        ProjectName = row["Project_Name"].ToString() ?? "",
                        SubteamName = row["Subteam_Name"].ToString() ?? "",
                        Deadline = (day == "--" && month == "--") ? "N/A" : $"{day}/{month}{year}",
                        Priority = row["Task_Priority"]?.ToString() ?? "Medium",
                        Status = row["Task_Status"]?.ToString() ?? "Pending"
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error loading tasks: " + ex.Message;
            }
        }
    }
}