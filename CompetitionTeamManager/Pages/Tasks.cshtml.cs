using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Data;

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