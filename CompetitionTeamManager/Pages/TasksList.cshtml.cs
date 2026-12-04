using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace CompetitionTeamManager.Pages
{
    public class TasksListModel : PageModel
    {
        private readonly string _connectionString;

        public TasksListModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public class SubteamTask
        {
            public int TaskID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string AssignedTo { get; set; } = string.Empty;
            public string Deadline { get; set; } = string.Empty;
            public string Priority { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        public List<SubteamTask> SubteamTasks { get; set; } = new List<SubteamTask>();

        [BindProperty(SupportsGet = true)]
        public int SubteamId { get; set; } = 1;

        [BindProperty]
        public string NewTitle { get; set; } = string.Empty;

        [BindProperty]
        public string NewDescription { get; set; } = string.Empty;

        [BindProperty]
        public string NewDeliverables { get; set; } = string.Empty;

        [BindProperty]
        public string NewPriority { get; set; } = "Medium";

        [BindProperty]
        public int DueDay { get; set; } = 30;

        [BindProperty]
        public int DueMonth { get; set; } = 12;

        [BindProperty]
        public int ProjectId { get; set; } = 1;

        [BindProperty]
        public int LeadMemberId { get; set; } = 2;

        [BindProperty]
        public int AssignedMemberId { get; set; } = 2;

        public void OnGet()
        {
            LoadSubteamTasks();
        }

        public IActionResult OnPostCreateTask()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();

                try
                {
                    string getNextIdSql = "SELECT ISNULL(MAX(Task_ID), 0) + 1 FROM [TASK];";
                    SqlCommand idCmd = new SqlCommand(getNextIdSql, conn, tx);
                    int nextTaskId = Convert.ToInt32(idCmd.ExecuteScalar());

                    string insertTaskSql = @"
                        INSERT INTO [TASK] (
                            Task_ID, Task_Title, Task_Description, Task_Deliverables,
                            Task_Status, Task_Priority,
                            T_Start_Date_Day, T_Start_Date_Month, T_Start_Date_Year,
                            T_Due_Date_Day, T_Due_Date_Month,
                            Project_ID, Subteam_ID, Lead_Member_ID
                        )
                        VALUES (
                            @Task_ID, @Task_Title, @Task_Description, @Task_Deliverables,
                            'Pending', @Task_Priority,
                            @Start_Day, @Start_Month, @Start_Year,
                            @Due_Day, @Due_Month,
                            @Project_ID, @Subteam_ID, @Lead_Member_ID
                        );";

                    SqlCommand cmd = new SqlCommand(insertTaskSql, conn, tx);
                    cmd.Parameters.AddWithValue("@Task_ID", nextTaskId);
                    cmd.Parameters.AddWithValue("@Task_Title", NewTitle);
                    cmd.Parameters.AddWithValue("@Task_Description", (object?)NewDescription ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Task_Deliverables", (object?)NewDeliverables ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Task_Priority", NewPriority);
                    cmd.Parameters.AddWithValue("@Start_Day", DateTime.Now.Day);
                    cmd.Parameters.AddWithValue("@Start_Month", DateTime.Now.Month);
                    cmd.Parameters.AddWithValue("@Start_Year", DateTime.Now.Year);
                    cmd.Parameters.AddWithValue("@Due_Day", DueDay);
                    cmd.Parameters.AddWithValue("@Due_Month", DueMonth);
                    cmd.Parameters.AddWithValue("@Project_ID", ProjectId);
                    cmd.Parameters.AddWithValue("@Subteam_ID", SubteamId);
                    cmd.Parameters.AddWithValue("@Lead_Member_ID", LeadMemberId);
                    cmd.ExecuteNonQuery();

                    if (AssignedMemberId > 0)
                    {
                        string assignSql = @"
                            INSERT INTO [MEMBER_WORKS_ON_TASK] (Member_ID, Task_ID)
                            VALUES (@Member_ID, @Task_ID);";
                        SqlCommand assignCmd = new SqlCommand(assignSql, conn, tx);
                        assignCmd.Parameters.AddWithValue("@Member_ID", AssignedMemberId);
                        assignCmd.Parameters.AddWithValue("@Task_ID", nextTaskId);
                        assignCmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }

            return RedirectToPage(new { SubteamId });
        }

        public IActionResult OnPostDeleteTask(int taskId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    DELETE FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @Task_ID;
                    DELETE FROM [TASK_DOCUMENT]        WHERE Task_ID = @Task_ID;
                    DELETE FROM [TASK]                 WHERE Task_ID = @Task_ID;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Task_ID", taskId);
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage(new { SubteamId });
        }

        private void LoadSubteamTasks()
        {
            SubteamTasks.Clear();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT
                        T.Task_ID,
                        T.Task_Title,
                        T.Task_Status,
                        T.Task_Priority,
                        T.T_Due_Date_Day,
                        T.T_Due_Date_Month,
                        ISNULL(U.First_Name + ' ' + U.Last_Name, 'Unassigned') AS AssignedTo
                    FROM [TASK] T
                    LEFT JOIN [MEMBER_WORKS_ON_TASK] MWT ON T.Task_ID     = MWT.Task_ID
                    LEFT JOIN [User] U                   ON MWT.Member_ID = U.UserID
                    WHERE T.Subteam_ID = @Subteam_ID
                    ORDER BY T.T_Due_Date_Month ASC, T.T_Due_Date_Day ASC;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Subteam_ID", SubteamId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string day = reader["T_Due_Date_Day"]?.ToString() ?? "--";
                        string month = reader["T_Due_Date_Month"]?.ToString() ?? "--";

                        SubteamTasks.Add(new SubteamTask
                        {
                            TaskID = Convert.ToInt32(reader["Task_ID"]),
                            Title = reader["Task_Title"].ToString() ?? "",
                            AssignedTo = reader["AssignedTo"].ToString() ?? "Unassigned",
                            Deadline = $"{day}/{month}",
                            Priority = reader["Task_Priority"]?.ToString() ?? "Medium",
                            Status = reader["Task_Status"]?.ToString() ?? "Pending"
                        });
                    }
                }
            }
        }
    }
}