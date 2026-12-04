using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace CompetitionTeamManager.Pages
{
    public class SubteamPeopleModel : PageModel
    {
        private readonly string _connectionString;

        public SubteamPeopleModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        public class Member
        {
            public int UserID { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Major { get; set; } = string.Empty;
            public string TeamJoinDate { get; set; } = string.Empty;
            public bool IsActive { get; set; }
        }

        public List<Member> Members { get; set; } = new List<Member>();

        [BindProperty(SupportsGet = true)]
        public int SubteamId { get; set; } = 1;

        [BindProperty]
        public int MemberIdInput { get; set; }

        public void OnGet()
        {
            LoadSubteamMembers();
        }

        public IActionResult OnPostAddMember()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    IF NOT EXISTS (SELECT 1 FROM [BELONGS_TO] WHERE Subteam_ID = @Subteam_ID AND Member_ID = @Member_ID)
                    BEGIN
                        INSERT INTO [BELONGS_TO] (Subteam_ID, Member_ID)
                        VALUES (@Subteam_ID, @Member_ID);
                    END";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Subteam_ID", SubteamId);
                cmd.Parameters.AddWithValue("@Member_ID", MemberIdInput);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage(new { SubteamId });
        }

        public IActionResult OnPostRemoveMember(int memberId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    DELETE FROM [BELONGS_TO]
                    WHERE Subteam_ID = @Subteam_ID
                      AND Member_ID  = @Member_ID;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Subteam_ID", SubteamId);
                cmd.Parameters.AddWithValue("@Member_ID", memberId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage(new { SubteamId });
        }

        private void LoadSubteamMembers()
        {
            Members.Clear();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT
                        U.UserID,
                        U.First_Name + ' ' + U.Last_Name AS FullName,
                        U.Email,
                        ISNULL(U.Major, 'N/A') AS Major,
                        M.Team_join_date,
                        U.IsActive
                    FROM [BELONGS_TO] B
                    JOIN [MEMBER] M ON B.Member_ID = M.UserID
                    JOIN [User]   U ON M.UserID    = U.UserID
                    WHERE B.Subteam_ID = @Subteam_ID
                      AND U.IsActive   = 1
                    ORDER BY U.First_Name, U.Last_Name;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Subteam_ID", SubteamId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Members.Add(new Member
                        {
                            UserID = Convert.ToInt32(reader["UserID"]),
                            Name = reader["FullName"].ToString() ?? "",
                            Email = reader["Email"].ToString() ?? "",
                            Major = reader["Major"].ToString() ?? "",
                            TeamJoinDate = reader["Team_join_date"] == DBNull.Value
                                ? "N/A"
                                : Convert.ToDateTime(reader["Team_join_date"]).ToString("yyyy-MM-dd"),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
        }
    }
}