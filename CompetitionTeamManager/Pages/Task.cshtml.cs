using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace CompetitionTeamManager.Pages
{
    public class TaskModel : PageModel
    {
        private readonly string _connectionString;

        public TaskModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public class TaskDetailInfo
        {
            public int TaskID { get; set; }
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
        }

        public TaskDetailInfo CurrentTask { get; set; } = new TaskDetailInfo();
        public List<SubmissionItem> Submissions { get; set; } = new List<SubmissionItem>();
        public List<AssistanceItem> AssistanceRequests { get; set; } = new List<AssistanceItem>();

        [BindProperty(SupportsGet = true)]
        public int TaskId { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int MemberId { get; set; } = 2;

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

        public void OnGet()
        {
            LoadTaskDetails();
            LoadSubmissions();
            LoadAssistanceRequests();
        }

        public IActionResult OnPostUpdateStatus()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE [TASK] SET Task_Status = @Task_Status WHERE Task_ID = @Task_ID;";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Task_Status", NewStatus);
                cmd.Parameters.AddWithValue("@Task_ID", TaskId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage(new { TaskId, MemberId });
        }

        public IActionResult OnPostSubmitDocument()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();

                try
                {
                    SqlCommand idCmd = new SqlCommand("SELECT ISNULL(MAX(Document_ID), 0) + 1 FROM [DOCUMENT];", conn, tx);
                    int nextDocId = Convert.ToInt32(idCmd.ExecuteScalar());

                    string insertDoc = @"
                        INSERT INTO [DOCUMENT] (
                            Document_ID, Document_Filename, Document_FilePath, Document_Type,
                            Document_Fileformat, D_Upload_Date_Day, D_Upload_Date_Month, D_Upload_Date_Year, [User_ID]
                        )
                        VALUES (
                            @Doc_ID, @Filename, @FilePath, 'Submission',
                            @Format, @Day, @Month, @Year, @User_ID
                        );";

                    string ext = FileNameInput.Contains('.')
                        ? FileNameInput.Substring(FileNameInput.LastIndexOf('.') + 1)
                        : "file";

                    SqlCommand docCmd = new SqlCommand(insertDoc, conn, tx);
                    docCmd.Parameters.AddWithValue("@Doc_ID", nextDocId);
                    docCmd.Parameters.AddWithValue("@Filename", FileNameInput);
                    docCmd.Parameters.AddWithValue("@FilePath", string.IsNullOrWhiteSpace(FilePathInput) ? $"/submissions/{FileNameInput}" : FilePathInput);
                    docCmd.Parameters.AddWithValue("@Format", ext);
                    docCmd.Parameters.AddWithValue("@Day", DateTime.Now.Day);
                    docCmd.Parameters.AddWithValue("@Month", DateTime.Now.Month);
                    docCmd.Parameters.AddWithValue("@Year", DateTime.Now.Year);
                    docCmd.Parameters.AddWithValue("@User_ID", MemberId);
                    docCmd.ExecuteNonQuery();

                    SqlCommand linkCmd = new SqlCommand("INSERT INTO [TASK_DOCUMENT] (Task_ID, Document_ID) VALUES (@Task_ID, @Doc_ID);", conn, tx);
                    linkCmd.Parameters.AddWithValue("@Task_ID", TaskId);
                    linkCmd.Parameters.AddWithValue("@Doc_ID", nextDocId);
                    linkCmd.ExecuteNonQuery();

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }

            return RedirectToPage(new { TaskId, MemberId });
        }

        public IActionResult OnPostRequestHelp()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand idCmd = new SqlCommand("SELECT ISNULL(MAX(Request_ID), 0) + 1 FROM [ASSISTANCE_REQUEST];", conn);
                int nextRequestId = Convert.ToInt32(idCmd.ExecuteScalar());

                string query = @"
                    INSERT INTO [ASSISTANCE_REQUEST] (Request_ID, Title, Status, feedback_date, Description, UserID)
                    VALUES (@Request_ID, @Title, 'Pending', GETDATE(), @Description, @UserID);";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Request_ID", nextRequestId);
                cmd.Parameters.AddWithValue("@Title", RequestTitle);
                cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(RequestDescription) ? RequestTitle : RequestDescription);
                cmd.Parameters.AddWithValue("@UserID", MemberId);
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage(new { TaskId, MemberId });
        }

        private void LoadTaskDetails()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT
                        T.Task_ID,
                        T.Task_Title,
                        T.Task_Description,
                        T.Task_Deliverables,
                        T.Task_Status,
                        T.Task_Priority,
                        T.T_Start_Date_Day,
                        T.T_Start_Date_Month,
                        T.T_Start_Date_Year,
                        T.T_Due_Date_Day,
                        T.T_Due_Date_Month,
                        P.Project_Name,
                        S.Subteam_Name,
                        ISNULL(L.First_Name + ' ' + L.Last_Name, 'N/A') AS AssignedByLead
                    FROM [TASK] T
                    JOIN [PROJECT] P   ON T.Project_ID     = P.Project_ID
                    JOIN [SUBTEAM] S   ON T.Subteam_ID     = S.Subteam_ID
                    LEFT JOIN [User] L ON T.Lead_Member_ID = L.UserID
                    WHERE T.Task_ID = @Task_ID;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Task_ID", TaskId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        CurrentTask = new TaskDetailInfo
                        {
                            TaskID = Convert.ToInt32(reader["Task_ID"]),
                            Title = reader["Task_Title"].ToString() ?? "",
                            Description = reader["Task_Description"]?.ToString() ?? "",
                            Deliverables = reader["Task_Deliverables"]?.ToString() ?? "",
                            Status = reader["Task_Status"]?.ToString() ?? "Pending",
                            Priority = reader["Task_Priority"]?.ToString() ?? "Medium",
                            StartDate = $"{reader["T_Start_Date_Day"]}/{reader["T_Start_Date_Month"]}/{reader["T_Start_Date_Year"]}",
                            DueDate = $"{reader["T_Due_Date_Day"]}/{reader["T_Due_Date_Month"]}",
                            ProjectName = reader["Project_Name"].ToString() ?? "",
                            SubteamName = reader["Subteam_Name"].ToString() ?? "",
                            AssignedByLead = reader["AssignedByLead"].ToString() ?? "N/A"
                        };
                    }
                }
            }
        }

        private void LoadSubmissions()
        {
            Submissions.Clear();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT
                        D.Document_ID,
                        D.Document_Filename,
                        D.Document_FilePath,
                        D.D_Upload_Date_Day,
                        D.D_Upload_Date_Month,
                        D.D_Upload_Date_Year,
                        F.Feedback_ID,
                        F.Comment,
                        F.Rating,
                        ISNULL(U.First_Name + ' ' + U.Last_Name, '') AS ReviewedBy
                    FROM [TASK_DOCUMENT] TD
                    JOIN [DOCUMENT] D      ON TD.Document_ID = D.Document_ID
                    LEFT JOIN [FEEDBACK] F ON D.Document_ID  = F.Document_ID
                    LEFT JOIN [User] U     ON F.UserID       = U.UserID
                    WHERE TD.Task_ID = @Task_ID;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Task_ID", TaskId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Submissions.Add(new SubmissionItem
                        {
                            DocumentID = Convert.ToInt32(reader["Document_ID"]),
                            Filename = reader["Document_Filename"].ToString() ?? "",
                            FilePath = reader["Document_FilePath"]?.ToString() ?? "",
                            UploadDate = $"{reader["D_Upload_Date_Day"]}/{reader["D_Upload_Date_Month"]}/{reader["D_Upload_Date_Year"]}",
                            FeedbackID = reader["Feedback_ID"] == DBNull.Value ? null : Convert.ToInt32(reader["Feedback_ID"]),
                            Comment = reader["Comment"]?.ToString() ?? "",
                            Rating = reader["Rating"] == DBNull.Value ? null : Convert.ToInt32(reader["Rating"]),
                            ReviewedBy = reader["ReviewedBy"]?.ToString() ?? ""
                        });
                    }
                }
            }
        }

        private void LoadAssistanceRequests()
        {
            AssistanceRequests.Clear();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT
                        AR.Request_ID,
                        AR.Title,
                        AR.Description,
                        AR.Status,
                        AR.feedback_date,
                        U.First_Name + ' ' + U.Last_Name AS RequestedBy
                    FROM [ASSISTANCE_REQUEST] AR
                    JOIN [User] U ON AR.UserID = U.UserID
                    WHERE AR.UserID = @Member_ID;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Member_ID", MemberId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AssistanceRequests.Add(new AssistanceItem
                        {
                            RequestID = Convert.ToInt32(reader["Request_ID"]),
                            Title = reader["Title"]?.ToString() ?? "",
                            Description = reader["Description"]?.ToString() ?? "",
                            Status = reader["Status"]?.ToString() ?? "Pending",
                            RequestedBy = reader["RequestedBy"]?.ToString() ?? "",
                            Date = reader["feedback_date"] == DBNull.Value
                                ? "N/A"
                                : Convert.ToDateTime(reader["feedback_date"]).ToString("yyyy-MM-dd")
                        });
                    }
                }
            }
        }
    }
}