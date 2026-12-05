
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
            string connectionString =
                "Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=competition_team_manager; Integrated Security=True; TrustServerCertificate=True;";

            _conn = new SqlConnection(connectionString);
        }


        // Get All Projects for Member View

        public DataTable GetProjects()
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    P.Project_ID,
                    P.Project_Name,
                    P.Project_Status,
                    P.P_Start_Date_Day,
                    P.P_Start_Date_Month,
                    P.P_Start_Date_Year,
                    P.Project_IsVisible,
                    STRING_AGG(S.Subteam_Name, ', ') AS Subteam_Names
                FROM [PROJECT] P
                LEFT JOIN [SUBTEAM_WORKS_ON_PROJECT] SWP
                    ON P.Project_ID = SWP.Project_ID
                LEFT JOIN [SUBTEAM] S
                    ON SWP.Subteam_ID = S.Subteam_ID
                GROUP BY
                    P.Project_ID,
                    P.Project_Name,
                    P.Project_Status,
                    P.P_Start_Date_Day,
                    P.P_Start_Date_Month,
                    P.P_Start_Date_Year,
                    P.Project_IsVisible
                ORDER BY
                    P.P_Start_Date_Year DESC,
                    P.P_Start_Date_Month DESC,
                    P.P_Start_Date_Day DESC;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);
                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error in GetProjects: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Get Projects for Subteam Lead

        public DataTable GetProjectsForSubteamLead(int memberID)
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    P.Project_ID,
                    P.Project_Name,
                    P.Project_Status,
                    P.P_Start_Date_Day,
                    P.P_Start_Date_Month,
                    P.P_Start_Date_Year,
                    P.Project_IsVisible,
                    S.Subteam_ID,
                    S.Subteam_Name
                FROM [LEADS_SUBTEAM] L
                JOIN [SUBTEAM] S
                    ON L.Subteam_ID = S.Subteam_ID
                JOIN [SUBTEAM_WORKS_ON_PROJECT] SWP
                    ON S.Subteam_ID = SWP.Subteam_ID
                JOIN [PROJECT] P
                    ON SWP.Project_ID = P.Project_ID
                WHERE L.Member_ID = @Member_ID
                ORDER BY
                    P.P_Start_Date_Year DESC,
                    P.P_Start_Date_Month DESC,
                    P.P_Start_Date_Day DESC;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                sql_cmd.Parameters.AddWithValue("@Member_ID", memberID);

                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Add Project

        public bool AddProjectForSubteamLead(
            int memberID,
            int subteamID,
            string projectName,
            string projectStatus,
            int startDay,
            int startMonth,
            int startYear,
            bool isVisible)
        {
            bool added = false;

            try
            {
                _conn.Open();

                using SqlTransaction transaction =
                    _conn.BeginTransaction(IsolationLevel.Serializable);

                string query = @"
                    IF NOT EXISTS
                    (
                        SELECT 1
                        FROM [LEADS_SUBTEAM]
                        WHERE Member_ID = @Member_ID
                          AND Subteam_ID = @Subteam_ID
                    )
                    BEGIN
                        SELECT 0;
                        RETURN;
                    END;

                    DECLARE @NewProjectID INT;

                    SELECT @NewProjectID = ISNULL(MAX(Project_ID), 0) + 1
                    FROM [PROJECT] WITH (UPDLOCK, HOLDLOCK);

                    INSERT INTO [PROJECT]
                    (
                        Project_ID,
                        Project_Name,
                        Project_Status,
                        P_Start_Date_Day,
                        P_Start_Date_Month,
                        P_Start_Date_Year,
                        Project_IsVisible
                    )
                    VALUES
                    (
                        @NewProjectID,
                        @Project_Name,
                        @Project_Status,
                        @Start_Day,
                        @Start_Month,
                        @Start_Year,
                        @IsVisible
                    );

                    INSERT INTO [SUBTEAM_WORKS_ON_PROJECT]
                    (Subteam_ID, Project_ID)
                    VALUES
                    (@Subteam_ID, @NewProjectID);

                    SELECT 1;";

                using SqlCommand sql_cmd =
                    new SqlCommand(query, _conn, transaction);

                sql_cmd.Parameters.AddWithValue("@Member_ID", memberID);
                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);
                sql_cmd.Parameters.AddWithValue("@Project_Name", projectName);
                sql_cmd.Parameters.AddWithValue("@Project_Status", projectStatus);
                sql_cmd.Parameters.AddWithValue("@Start_Day", startDay);
                sql_cmd.Parameters.AddWithValue("@Start_Month", startMonth);
                sql_cmd.Parameters.AddWithValue("@Start_Year", startYear);
                sql_cmd.Parameters.AddWithValue("@IsVisible", isVisible);

                int result = Convert.ToInt32(sql_cmd.ExecuteScalar());

                if (result == 1)
                {
                    transaction.Commit();
                    added = true;
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error in AddProject: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return added;
        }


        // Update Project

        public bool UpdateProjectForSubteamLead(
            int memberID,
            int subteamID,
            int projectID,
            string projectName,
            string projectStatus,
            int startDay,
            int startMonth,
            int startYear,
            bool isVisible)
        {
            bool updated = false;

            try
            {
                _conn.Open();

                using SqlTransaction transaction =
                    _conn.BeginTransaction(IsolationLevel.Serializable);

                string query = @"
                    IF EXISTS
                    (
                        SELECT 1
                        FROM [LEADS_SUBTEAM] L
                        JOIN [SUBTEAM_WORKS_ON_PROJECT] SWP
                            ON L.Subteam_ID = SWP.Subteam_ID
                        WHERE L.Member_ID = @Member_ID
                          AND L.Subteam_ID = @Subteam_ID
                          AND SWP.Project_ID = @Project_ID
                    )
                    BEGIN
                        UPDATE [PROJECT]
                        SET
                            Project_Name = @Project_Name,
                            Project_Status = @Project_Status,
                            P_Start_Date_Day = @Start_Day,
                            P_Start_Date_Month = @Start_Month,
                            P_Start_Date_Year = @Start_Year,
                            Project_IsVisible = @IsVisible
                        WHERE Project_ID = @Project_ID;

                        SELECT @@ROWCOUNT;
                    END
                    ELSE
                    BEGIN
                        SELECT 0;
                    END;";

                using SqlCommand sql_cmd =
                    new SqlCommand(query, _conn, transaction);

                sql_cmd.Parameters.AddWithValue("@Member_ID", memberID);
                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);
                sql_cmd.Parameters.AddWithValue("@Project_ID", projectID);
                sql_cmd.Parameters.AddWithValue("@Project_Name", projectName);
                sql_cmd.Parameters.AddWithValue("@Project_Status", projectStatus);
                sql_cmd.Parameters.AddWithValue("@Start_Day", startDay);
                sql_cmd.Parameters.AddWithValue("@Start_Month", startMonth);
                sql_cmd.Parameters.AddWithValue("@Start_Year", startYear);
                sql_cmd.Parameters.AddWithValue("@IsVisible", isVisible);

                int result = Convert.ToInt32(sql_cmd.ExecuteScalar());

                if (result > 0)
                {
                    transaction.Commit();
                    updated = true;
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error in UpdateProject: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return updated;
        }


        // Remove Project from Subteam

        public bool RemoveProjectFromSubteamForLead(
            int memberID,
            int subteamID,
            int projectID)
        {
            bool removed = false;

            try
            {
                _conn.Open();

                using SqlTransaction transaction =
                    _conn.BeginTransaction(IsolationLevel.Serializable);

                string query = @"
                    IF EXISTS
                    (
                        SELECT 1
                        FROM [LEADS_SUBTEAM] L
                        JOIN [SUBTEAM_WORKS_ON_PROJECT] SWP
                            ON L.Subteam_ID = SWP.Subteam_ID
                        WHERE L.Member_ID = @Member_ID
                          AND L.Subteam_ID = @Subteam_ID
                          AND SWP.Project_ID = @Project_ID
                    )
                    BEGIN
                        DECLARE @LinkCount INT;

                        SELECT @LinkCount = COUNT(*)
                        FROM [SUBTEAM_WORKS_ON_PROJECT]
                        WHERE Project_ID = @Project_ID;

                        IF @LinkCount > 1
                        BEGIN
                            DELETE FROM [SUBTEAM_WORKS_ON_PROJECT]
                            WHERE Subteam_ID = @Subteam_ID
                              AND Project_ID = @Project_ID;

                            SELECT @@ROWCOUNT;
                        END
                        ELSE
                        BEGIN
                            SELECT 0;
                        END
                    END
                    ELSE
                    BEGIN
                        SELECT 0;
                    END;";

                using SqlCommand sql_cmd =
                    new SqlCommand(query, _conn, transaction);

                sql_cmd.Parameters.AddWithValue("@Member_ID", memberID);
                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);
                sql_cmd.Parameters.AddWithValue("@Project_ID", projectID);

                int result = Convert.ToInt32(sql_cmd.ExecuteScalar());

                if (result == 1)
                {
                    transaction.Commit();
                    removed = true;
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error in RemoveProject: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return removed;
        }


        // Get Subteams for Subteam Lead

        public DataTable GetSubteamsForSubteamLead(int memberID)
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    S.Subteam_ID,
                    S.Subteam_Name
                FROM [LEADS_SUBTEAM] L
                JOIN [SUBTEAM] S
                    ON L.Subteam_ID = S.Subteam_ID
                WHERE L.Member_ID = @Member_ID;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                sql_cmd.Parameters.AddWithValue("@Member_ID", memberID);

                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Get All Subteams for Member View

        public DataTable GetSubteamsForMemberView()
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    S.Subteam_ID,
                    S.Subteam_Name,
                    S.Subteam_Description,
                    STRING_AGG(
                        CONCAT(U.First_Name, ' ', U.Last_Name),
                        ', '
                    ) AS LeadNames
                FROM [SUBTEAM] S
                LEFT JOIN [LEADS_SUBTEAM] L
                    ON L.Subteam_ID = S.Subteam_ID
                LEFT JOIN [User] U
                    ON U.UserID = L.Member_ID
                GROUP BY
                    S.Subteam_ID,
                    S.Subteam_Name,
                    S.Subteam_Description
                ORDER BY S.Subteam_Name;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);
                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Get Subteam Details

        public DataTable GetSubteamDetails(int subteamID)
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    S.Subteam_ID,
                    S.Subteam_Name,
                    S.Subteam_Description,
                    T.Team_Name
                FROM [SUBTEAM] S
                JOIN [TEAM] T
                    ON S.Team_ID = T.Team_ID
                WHERE S.Subteam_ID = @Subteam_ID;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);

                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Get Subteam Leads

        public DataTable GetSubteamLeads(int subteamID)
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    U.UserID,
                    U.First_Name,
                    U.Last_Name,
                    U.Email
                FROM [LEADS_SUBTEAM] L
                JOIN [User] U
                    ON L.Member_ID = U.UserID
                WHERE L.Subteam_ID = @Subteam_ID
                  AND U.IsActive = 1;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);

                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Get Subteam Members

        public DataTable GetSubteamMembers(int subteamID)
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    U.UserID,
                    U.First_Name,
                    U.Last_Name,
                    U.Email,
                    M.Team_join_date,
                    CASE
                        WHEN EXISTS
                        (
                            SELECT 1
                            FROM [LEADS_SUBTEAM] L
                            WHERE L.Subteam_ID = B.Subteam_ID
                              AND L.Member_ID = B.Member_ID
                        )
                        THEN 'Subteam Lead'
                        ELSE 'Member'
                    END AS Member_Role
                FROM [BELONGS_TO] B
                JOIN [MEMBER] M
                    ON B.Member_ID = M.UserID
                JOIN [User] U
                    ON M.UserID = U.UserID
                WHERE B.Subteam_ID = @Subteam_ID
                  AND U.IsActive = 1
                ORDER BY U.First_Name, U.Last_Name;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);

                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Get Subteam Discussion Pages

        public DataTable GetSubteamDiscussionPages(int subteamID)
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    DP.page_ID,
                    DP.title,
                    DP.topic,
                    DP.creation_date,
                    CONCAT(U.First_Name, ' ', U.Last_Name) AS CreatedBy
                FROM [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP
                JOIN [DISCUSSION_PAGE] DP
                    ON SADP.page_ID = DP.page_ID
                JOIN [User] U
                    ON DP.User_ID = U.UserID
                WHERE SADP.Subteam_ID = @Subteam_ID
                ORDER BY DP.creation_date DESC;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);

                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Get Subteam Upcoming Events
        // Events are filtered by members who lead this subteam.
        // The database currently has no direct Event-Subteam relationship.

        public DataTable GetSubteamUpcomingEvents(int subteamID)
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT DISTINCT
                    E.Event_ID,
                    E.Event_Title,
                    E.Event_Description,
                    E.Event_Date_Day,
                    E.Event_Date_Month,
                    E.Event_Date_Year,
                    CONCAT(U.First_Name, ' ', U.Last_Name) AS CreatedBy
                FROM [EVENT] E
                JOIN [LEADS_SUBTEAM] L
                    ON E.Member_ID = L.Member_ID
                JOIN [User] U
                    ON E.Member_ID = U.UserID
                WHERE L.Subteam_ID = @Subteam_ID
                  AND E.Event_Date_Year IS NOT NULL
                  AND E.Event_Date_Month IS NOT NULL
                  AND E.Event_Date_Day IS NOT NULL
                  AND TRY_CONVERT(
                        DATE,
                        CONCAT(
                            E.Event_Date_Year, '-',
                            E.Event_Date_Month, '-',
                            E.Event_Date_Day
                        )
                      ) >= CAST(GETDATE() AS DATE)
                ORDER BY
                    E.Event_Date_Year,
                    E.Event_Date_Month,
                    E.Event_Date_Day;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);

                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }



        // Get Subteam Documents

        public DataTable GetSubteamDocuments(int subteamID)
        {
            DataTable DT = new DataTable();

            string query = @"
        SELECT DISTINCT
            D.Document_ID,
            D.Document_Filename AS Filename,
            D.Document_FilePath AS FilePath,
            D.Document_Type AS Type,
            D.Document_Fileformat AS Fileformat,
            D.D_Upload_Date_Day,
            D.D_Upload_Date_Month,
            D.D_Upload_Date_Year,
            P.Project_Name,
            CONCAT(U.First_Name, ' ', U.Last_Name) AS UploadedBy
        FROM [SUBTEAM_WORKS_ON_PROJECT] SWP
        JOIN [PROJECT] P
            ON SWP.Project_ID = P.Project_ID
        JOIN [ATTACHED_TO] A
            ON P.Project_ID = A.Project_ID
        JOIN [DOCUMENT] D
            ON A.Document_ID = D.Document_ID
        JOIN [User] U
            ON D.User_ID = U.UserID
        WHERE SWP.Subteam_ID = @Subteam_ID
        ORDER BY
            D.D_Upload_Date_Year DESC,
            D.D_Upload_Date_Month DESC,
            D.D_Upload_Date_Day DESC;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);

                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;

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

        // TODO: Executing your SQL Command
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

    }
}
