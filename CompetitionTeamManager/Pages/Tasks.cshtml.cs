using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace CompetitionTeamManager.Pages
{
    public class TasksModel : PageModel
    {
        private readonly string _connectionString;

        public TasksModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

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

        [BindProperty(SupportsGet = true)]
        public int MemberId { get; set; } = 2;

        public void OnGet()
        {
            LoadMemberTasks();
        }

        public IActionResult OnPostUpdateStatus(int taskId, string newStatus)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    UPDATE [TASK]
                    SET Task_Status = @Task_Status
                    WHERE Task_ID = @Task_ID;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Task_Status", newStatus);
                cmd.Parameters.AddWithValue("@Task_ID", taskId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage(new { MemberId });
        }

        private void LoadMemberTasks()
        {
            MyTasks.Clear();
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
                        P.Project_Name,
                        S.Subteam_Name
                    FROM [TASK] T
                    JOIN [MEMBER_WORKS_ON_TASK] MWT ON T.Task_ID    = MWT.Task_ID
                    JOIN [PROJECT] P                ON T.Project_ID = P.Project_ID
                    JOIN [SUBTEAM] S                ON T.Subteam_ID = S.Subteam_ID
                    WHERE MWT.Member_ID = @Member_ID
                    ORDER BY T.T_Due_Date_Month ASC, T.T_Due_Date_Day ASC;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Member_ID", MemberId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string day = reader["T_Due_Date_Day"]?.ToString() ?? "--";
                        string month = reader["T_Due_Date_Month"]?.ToString() ?? "--";

                        MyTasks.Add(new MemberTask
                        {
                            TaskID = Convert.ToInt32(reader["Task_ID"]),
                            Title = reader["Task_Title"].ToString() ?? "",
                            ProjectName = reader["Project_Name"].ToString() ?? "",
                            SubteamName = reader["Subteam_Name"].ToString() ?? "",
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