using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class TaskModel : PageModel
    {
        private readonly DB_class _db = new DB_class();

        public class TaskDetailInfo
        {
            public int TaskID { get; set; }
            public int SubteamID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Deliverables { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string Priority { get; set; } = string.Empty;
            public string StartDate { get; set; } = string.Empty;
            public string DueDate { get; set; } = string.Empty;
            public string ProjectName { get; set; } = string.Empty;
            public string SubteamName { get; set; } = string.Empty;
            public string AssignedByLead { get; set; } = string.Empty;
        }

        public class SubmissionItem
        {
            public int DocumentID { get; set; }
            public string Filename { get; set; } = string.Empty;
            public string FilePath { get; set; } = string.Empty;
            public string UploadDate { get; set; } = string.Empty;
            public string UploaderName { get; set; } = string.Empty;
            public int? FeedbackID { get; set; }
            public string Comment { get; set; } = string.Empty;
            public int? Rating { get; set; }
            public string ReviewedBy { get; set; } = string.Empty;
        }

        public class AssistanceItem
        {
            public int RequestID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string RequestedBy { get; set; } = string.Empty;
            public string Date { get; set; } = string.Empty;
            public string Response { get; set; } = string.Empty;
            public string ResponseDate { get; set; } = string.Empty;
        }

        public TaskDetailInfo CurrentTask { get; set; } = new TaskDetailInfo();
        public List<SubmissionItem> Submissions { get; set; } = new List<SubmissionItem>();
        public List<AssistanceItem> AssistanceRequests { get; set; } = new List<AssistanceItem>();

        [BindProperty(SupportsGet = true)]
        public int TaskId { get; set; } = 1;

        public int MemberId { get; set; }

        [BindProperty]
        public string NewStatus { get; set; } = string.Empty;

        [BindProperty]
        public string FileNameInput { get; set; } = string.Empty;

        [BindProperty]
        public string FilePathInput { get; set; } = string.Empty;

        [BindProperty]
        public string RequestTitle { get; set; } = string.Empty;

        [BindProperty]
        public string RequestDescription { get; set; } = string.Empty;

        [BindProperty]
        public string DiscussionTitle { get; set; } = string.Empty;

        [BindProperty]
        public string DiscussionDescription { get; set; } = string.Empty;

        [TempData]
        public string ErrorMessage { get; set; } = string.Empty;

        private int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserID") ?? 2;
        }

        public void OnGet()
        {
            MemberId = GetCurrentUserId();
            LoadTaskDetails();
            LoadSubmissions();
            LoadAssistanceRequests();
        }

        public IActionResult OnPostUpdateStatus()
        {
            if (string.IsNullOrWhiteSpace(NewStatus))
            {
                ErrorMessage = "Status cannot be empty.";
                return RedirectToPage(new { TaskId });
            }

            try
            {
                _db.Task_UpdateStatus(TaskId, NewStatus);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error updating status: " + ex.Message;
            }

            return RedirectToPage(new { TaskId });
        }

        public IActionResult OnPostSubmitDocument()
        {
            if (string.IsNullOrWhiteSpace(FileNameInput))
            {
                ErrorMessage = "File name is required before submitting.";
                return RedirectToPage(new { TaskId });
            }

            try
            {
                int currentUserId = GetCurrentUserId();
                _db.Task_SubmitDocument(TaskId, currentUserId, FileNameInput, FilePathInput);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error submitting document: " + ex.Message;
            }

            return RedirectToPage(new { TaskId });
        }

        public IActionResult OnPostRequestHelp()
        {
            if (string.IsNullOrWhiteSpace(RequestTitle))
            {
                ErrorMessage = "Request title is required.";
                return RedirectToPage(new { TaskId });
            }

            try
            {
                int currentUserId = GetCurrentUserId();
                _db.Task_RequestAssistance(TaskId, currentUserId, RequestTitle, RequestDescription);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error requesting help: " + ex.Message;
            }

            return RedirectToPage(new { TaskId });
        }

        public IActionResult OnPostCreateDiscussion()
        {
            if (string.IsNullOrWhiteSpace(DiscussionTitle))
            {
                ErrorMessage = "Discussion title is required.";
                return RedirectToPage(new { TaskId });
            }

            try
            {
                int currentUserId = GetCurrentUserId();
                int discId = _db.Task_CreateDiscussion(TaskId, currentUserId, DiscussionTitle, DiscussionDescription);
                if (discId > 0)
                {
                    return RedirectToPage("/DiscussionPage", new { id = discId });
                }
                ErrorMessage = "Discussion page could not be created.";
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error creating discussion page: " + ex.Message;
            }

            return RedirectToPage(new { TaskId });
        }

        private void LoadTaskDetails()
        {
            try
            {
                DataTable dt = _db.Task_GetDetails(TaskId);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    string startDate = (row["T_Start_Date_Day"] == DBNull.Value || row["T_Start_Date_Month"] == DBNull.Value || row["T_Start_Date_Year"] == DBNull.Value)
                        ? "N/A"
                        : $"{row["T_Start_Date_Day"]}/{row["T_Start_Date_Month"]}/{row["T_Start_Date_Year"]}";

                    string dueDate = (row["T_Due_Date_Day"] == DBNull.Value || row["T_Due_Date_Month"] == DBNull.Value)
                        ? "N/A"
                        : $"{row["T_Due_Date_Day"]}/{row["T_Due_Date_Month"]}" + (row["T_Due_Date_Year"] == DBNull.Value ? "" : $"/{row["T_Due_Date_Year"]}");

                    CurrentTask = new TaskDetailInfo
                    {
                        TaskID = Convert.ToInt32(row["Task_ID"]),
                        SubteamID = Convert.ToInt32(row["Subteam_ID"]),
                        Title = row["Task_Title"].ToString() ?? "",
                        Description = row["Task_Description"]?.ToString() ?? "",
                        Deliverables = row["Task_Deliverables"]?.ToString() ?? "",
                        Status = row["Task_Status"]?.ToString() ?? "Pending",
                        Priority = row["Task_Priority"]?.ToString() ?? "Medium",
                        StartDate = startDate,
                        DueDate = dueDate,
                        ProjectName = row["Project_Name"].ToString() ?? "",
                        SubteamName = row["Subteam_Name"].ToString() ?? "",
                        AssignedByLead = row["AssignedByLead"].ToString() ?? "N/A"
                    };
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error loading task details: " + ex.Message;
            }
        }

        private void LoadSubmissions()
        {
            Submissions.Clear();
            try
            {
                DataTable dt = _db.Task_GetSubmissions(TaskId);
                foreach (DataRow row in dt.Rows)
                {
                    string uploadDate = (row["D_Upload_Date_Day"] == DBNull.Value || row["D_Upload_Date_Month"] == DBNull.Value || row["D_Upload_Date_Year"] == DBNull.Value)
                        ? "N/A"
                        : $"{row["D_Upload_Date_Day"]}/{row["D_Upload_Date_Month"]}/{row["D_Upload_Date_Year"]}";

                    Submissions.Add(new SubmissionItem
                    {
                        DocumentID = Convert.ToInt32(row["Document_ID"]),
                        Filename = row["Document_Filename"].ToString() ?? "",
                        FilePath = row["Document_FilePath"]?.ToString() ?? "",
                        UploadDate = uploadDate,
                        UploaderName = row["UploaderName"]?.ToString() ?? "",
                        FeedbackID = row["Feedback_ID"] == DBNull.Value ? null : Convert.ToInt32(row["Feedback_ID"]),
                        Comment = row["Comment"]?.ToString() ?? "",
                        Rating = row["Rating"] == DBNull.Value ? null : Convert.ToInt32(row["Rating"]),
                        ReviewedBy = row["ReviewedBy"]?.ToString() ?? ""
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error loading submissions: " + ex.Message;
            }
        }

        private void LoadAssistanceRequests()
        {
            AssistanceRequests.Clear();
            try
            {
                DataTable dt = _db.Task_GetAssistanceRequests(TaskId);
                foreach (DataRow row in dt.Rows)
                {
                    AssistanceRequests.Add(new AssistanceItem
                    {
                        RequestID = Convert.ToInt32(row["Request_ID"]),
                        Title = row["Title"]?.ToString() ?? "",
                        Description = row["Description"]?.ToString() ?? "",
                        Status = row["Status"]?.ToString() ?? "Pending",
                        RequestedBy = row["RequestedBy"]?.ToString() ?? "",
                        Date = row["feedback_date"] == DBNull.Value
                            ? "N/A"
                            : Convert.ToDateTime(row["feedback_date"]).ToString("yyyy-MM-dd"),
                        Response = row["Response"]?.ToString() ?? "",
                        ResponseDate = row["Response_Date"] == DBNull.Value
                            ? ""
                            : Convert.ToDateTime(row["Response_Date"]).ToString("yyyy-MM-dd")
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error loading assistance requests: " + ex.Message;
            }
        }
    }
}
