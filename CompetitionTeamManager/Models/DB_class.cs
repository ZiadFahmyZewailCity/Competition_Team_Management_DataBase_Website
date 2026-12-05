using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CompetitionTeamManager.Models
{
    public class DB_class
    {
        private readonly SqlConnection _conn;

        public DB_class()
        {
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=competition_team_manager; Integrated Security=True; TrustServerCertificate=True;";
            _conn = new SqlConnection(connectionString);
        }

        // ============================================================
        // Outline for SQL Command
        // ============================================================

        /*
        // TO DO: Set if you need a return type or not
        // If you have a command that does a insert/delete/update you dont need a return type 
        // If you have a data retrieval command youll need a return type

        **DATA TYPE** sqlCommand_Name( TODO: Add the parameters you need )
        {
            DataTable DT_name = new DataTable();
            string query = @"// TODO: Paste your query here"; 

            try
            {
                //Open the connection
                _conn.Open();
                
                //Create the SQL command & Attach it to your specific SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // TODO: If your doing data retreival you may need to attach data to a parameter 
                // sql_cmd.Parameters.AddWithValue("@Param", value);

                // Command Query execution
                // sql_cmd.ExecuteNonQuery();

                // Data Retrieval Query Execution
                using SqlDataReader reader = sql_cmd.ExecuteReader();
                DT_name.Load(reader); 
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                //Close the connection regardless of if a exception occured or command was properly sent
                _conn.Close();
            }

            return DT_name;
        }
        */


        // ============================================================
        // SALMA'S METHODS
        // ============================================================

        public DataTable SignIn_CheckLogin(string username, string password)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT U.UserID, U.Username, U.First_Name, U.Last_Name,
                    CASE
                        WHEN A.UserID IS NOT NULL THEN 'Admin'
                        WHEN EXISTS (SELECT 1 FROM [LEADS_SUBTEAM] L WHERE L.Member_ID = U.UserID) THEN 'Subteam Lead'
                        WHEN M.UserID IS NOT NULL THEN 'Member'
                        ELSE 'Unknown'
                    END AS UserRole
                FROM [User] U
                LEFT JOIN [Admin]  A ON U.UserID = A.UserID
                LEFT JOIN [MEMBER] M ON U.UserID = M.UserID
                WHERE U.Username = @Username AND U.Password_ = @Password AND U.IsActive = 1";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }


        //returns the team name, mission, vision, and contact info.
        public DataTable Welcome_GetTeamInfo()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT Team_Name, Team_Mission, Team_Vision, Address, Email, Phone FROM [TEAM]";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }


    // returns milestones between two dates.
    // OR target_date IS NULL keeps milestones that have no date (review fix).
        public DataTable History_GetMilestones(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT mileStone_ID, title, status_, target_date, DESCRIPTION_
                             FROM [MILESTONE]
                             WHERE target_date BETWEEN @StartDate AND @EndDate
                             OR target_date IS NULL
                             ORDER BY target_date ASC";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }




        public DataTable Achievements_GetPublic(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT Achievement_ID, Title, Category, [Rank], Description, Achievement_date
                             FROM [ACHIEVEMENT]
                             WHERE IsVisible = 1
                               AND Achievement_date BETWEEN @StartDate AND @EndDate
                             ORDER BY Achievement_date DESC";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }
        // CONTACT US PAGE (query 2.1)
        public DataTable GetTeamContactInfo()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT Team_Name, Address, Email, Phone FROM [TEAM];";
            try
            {
                _conn.Open();
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);
                using SqlDataReader reader = sql_cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }

        // TEAM MEMBERS PAGE (queries 3.1a + 3.1b)
        // searchBy = "name" or "subteam", searchTerm = "" shows everyone
        // ============================================================
        public DataTable GetTeamMembers(string searchTerm, string searchBy)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    U.UserID,
                    U.First_Name,
                    U.Last_Name,
                    ISNULL(STRING_AGG(S.Subteam_Name, ', '), 'Unassigned') AS Subteam_Name,
                    ISNULL((
                        SELECT STRING_AGG(P.Project_Name, ', ')
                        FROM [PROJECT] P
                        WHERE P.Project_IsVisible = 1
                          AND P.Project_ID IN (
                              SELECT W.Project_ID
                              FROM [BELONGS_TO] B2
                              JOIN [SUBTEAM_WORKS_ON_PROJECT] W ON B2.Subteam_ID = W.Subteam_ID
                              WHERE B2.Member_ID = U.UserID)
                    ), 'None') AS Projects
                FROM [User] U
                JOIN [MEMBER] M          ON U.UserID     = M.UserID
                LEFT JOIN [BELONGS_TO] B ON M.UserID     = B.Member_ID
                LEFT JOIN [SUBTEAM] S    ON B.Subteam_ID = S.Subteam_ID
                WHERE U.IsActive = 1
                  AND (
                        @SearchTerm = ''
                     OR (@SearchBy = 'name'
                         AND (U.First_Name + ' ' + U.Last_Name) LIKE '%' + @SearchTerm + '%')
                     OR (@SearchBy = 'subteam'
                         AND S.Subteam_Name LIKE '%' + @SearchTerm + '%')
                  )
                GROUP BY U.UserID, U.First_Name, U.Last_Name
                ORDER BY U.First_Name, U.Last_Name;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? "");
                cmd.Parameters.AddWithValue("@SearchBy", searchBy ?? "name");
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }
        // ============================================================
        // GALLERY PAGE (query 8.5)
        // ============================================================
        public DataTable GetGalleryPhotos()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT Document_ID, Document_Filename, Document_FilePath,
                       D_Upload_Date_Day, D_Upload_Date_Month, D_Upload_Date_Year
                FROM [DOCUMENT]
                WHERE Document_Type = 'Gallery'
                ORDER BY D_Upload_Date_Year DESC, D_Upload_Date_Month DESC, D_Upload_Date_Day DESC;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }

        // EVENTS PAGE (query 7.2)
        // ============================================================
        public DataTable GetEvents()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    Event_ID,
                    Event_Title,
                    Event_Description,
                    DATEFROMPARTS(Event_Date_Year, Event_Date_Month, Event_Date_Day) AS Event_Date
                FROM [EVENT]
                ORDER BY Event_Date_Year ASC, Event_Date_Month ASC, Event_Date_Day ASC;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }

    }
}