using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Identity;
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


        /*
        // SQL Retrieval Query 
        // Returns all the tables meant to be used to populate the table
        // Uses Query 7.1a (Adjusted)
        */
        public DataTable sqlCommand_getTimelines(bool publicOnly = false)
        {
            DataTable DT_name = new DataTable();

            string query;

            if (publicOnly)
            {
                query = @"
                    SELECT timeLine_ID, title, DESCRIPTION_, isVisible
                    FROM [TIMELINE]
                    WHERE isVisible = 1
                    ORDER BY timeLine_ID ASC;
                    ";
            }
            else
            {
                query = @"
                    SELECT timeLine_ID, title, DESCRIPTION_, isVisible
                    FROM [TIMELINE]
                    ORDER BY timeLine_ID ASC;
                    ";
            }

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);
                using SqlDataReader reader = sql_cmd.ExecuteReader();

                DT_name.Load(reader);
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

            return DT_name;
        }


        // Get All Projects for Member View

        // DUAA: Retrieves all projects for the Member Projects page.
        // DUAA: LEFT JOIN keeps projects even when no subteam is linked to them.
        // DUAA: STRING_AGG combines the names of all subteams working on each project.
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
                    P.P_End_Date_Day,
                    P.P_End_Date_Month,
                    P.P_End_Date_Year,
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
                    P.P_End_Date_Day,
                    P.P_End_Date_Month,
                    P.P_End_Date_Year,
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


        // Get All Projects for Management View (Admin)

        public DataTable GetAllProjectsForManagement()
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
                    P.P_End_Date_Day,
                    P.P_End_Date_Month,
                    P.P_End_Date_Year,
                    P.Project_IsVisible,
                    S.Subteam_ID,
                    S.Subteam_Name
                FROM [SUBTEAM_WORKS_ON_PROJECT] SWP
                JOIN [SUBTEAM] S
                    ON SWP.Subteam_ID = S.Subteam_ID
                JOIN [PROJECT] P
                    ON SWP.Project_ID = P.Project_ID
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
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Get Projects for Subteam Lead

        // DUAA: Retrieves projects that belong to the subteams managed by the given Subteam Lead.
        // DUAA: memberID is used to find the lead's subteams through LEADS_SUBTEAM.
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
                    P.P_End_Date_Day,
                    P.P_End_Date_Month,
                    P.P_End_Date_Year,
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

        // DUAA: Adds a new project and creates its relationship with the selected subteam.
        // DUAA: A transaction keeps both INSERT operations together: both succeed or the changes are rolled back.
        // DUAA: ExecuteScalar reads the final SELECT result returned by the SQL query.
        public bool AddProject(
            int subteamID,
            string projectName,
            string projectStatus,
            int startDay,
            int startMonth,
            int startYear,
            int endDay,
            int endMonth,
            int endYear,
            bool isVisible)
        {
            bool added = false;

            try
            {
                _conn.Open();

                using SqlTransaction transaction =
                    _conn.BeginTransaction(IsolationLevel.Serializable);

                string query = @"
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
                        P_End_Date_Day,
                        P_End_Date_Month,
                        P_End_Date_Year,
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
                        @End_Day,
                        @End_Month,
                        @End_Year,
                        @IsVisible
                    );

                    INSERT INTO [SUBTEAM_WORKS_ON_PROJECT]
                    (Subteam_ID, Project_ID)
                    VALUES
                    (@Subteam_ID, @NewProjectID);

                    SELECT 1;";

                using SqlCommand sql_cmd =
                    new SqlCommand(query, _conn, transaction);

                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);
                sql_cmd.Parameters.AddWithValue("@Project_Name", projectName);
                sql_cmd.Parameters.AddWithValue("@Project_Status", projectStatus);
                sql_cmd.Parameters.AddWithValue("@Start_Day", startDay);
                sql_cmd.Parameters.AddWithValue("@Start_Month", startMonth);
                sql_cmd.Parameters.AddWithValue("@Start_Year", startYear);
                sql_cmd.Parameters.AddWithValue("@End_Day", endDay);
                sql_cmd.Parameters.AddWithValue("@End_Month", endMonth);
                sql_cmd.Parameters.AddWithValue("@End_Year", endYear);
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

        // DUAA: Updates project information only when the project is linked to the selected subteam.
        // DUAA: The transaction groups the existence check and UPDATE operation into one unit.
        public bool UpdateProject(
            int subteamID,
            int projectID,
            string projectName,
            string projectStatus,
            int startDay,
            int startMonth,
            int startYear,
            int endDay,
            int endMonth,
            int endYear,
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
                        FROM [SUBTEAM_WORKS_ON_PROJECT]
                        WHERE Subteam_ID = @Subteam_ID
                          AND Project_ID = @Project_ID
                    )
                    BEGIN
                        UPDATE [PROJECT]
                        SET
                            Project_Name = @Project_Name,
                            Project_Status = @Project_Status,
                            P_Start_Date_Day = @Start_Day,
                            P_Start_Date_Month = @Start_Month,
                            P_Start_Date_Year = @Start_Year,
                            P_End_Date_Day = @End_Day,
                            P_End_Date_Month = @End_Month,
                            P_End_Date_Year = @End_Year,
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

                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);
                sql_cmd.Parameters.AddWithValue("@Project_ID", projectID);
                sql_cmd.Parameters.AddWithValue("@Project_Name", projectName);
                sql_cmd.Parameters.AddWithValue("@Project_Status", projectStatus);
                sql_cmd.Parameters.AddWithValue("@Start_Day", startDay);
                sql_cmd.Parameters.AddWithValue("@Start_Month", startMonth);
                sql_cmd.Parameters.AddWithValue("@Start_Year", startYear);
                sql_cmd.Parameters.AddWithValue("@End_Day", endDay);
                sql_cmd.Parameters.AddWithValue("@End_Month", endMonth);
                sql_cmd.Parameters.AddWithValue("@End_Year", endYear);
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

        // DUAA: Removes the relationship between a project and a subteam, not the project record itself.
        // DUAA: The project is kept when it is linked to only one subteam, so it is not left without a subteam.
        // DUAA: The transaction protects the link-count check and DELETE operation.
        public bool RemoveProjectFromSubteam(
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
                    DECLARE @LinkCount INT;

                    SELECT @LinkCount = COUNT(*)
                    FROM [SUBTEAM_WORKS_ON_PROJECT] WITH (UPDLOCK, HOLDLOCK)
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
                    END;";

                using SqlCommand sql_cmd =
                    new SqlCommand(query, _conn, transaction);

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


        // Get All Subteams (Admin)

        // DUAA: Retrieves the list of subteams for display in the relevant pages and selection lists.
        public DataTable GetAllSubteams()
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    Subteam_ID,
                    Subteam_Name
                FROM [SUBTEAM]
                ORDER BY Subteam_Name;";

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


        // Get Subteams for Subteam Lead

        // DUAA: Retrieves only the subteams managed by the specified Subteam Lead.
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

        // DUAA: Retrieves subteam information for the Member Subteams page.
        // DUAA: STRING_AGG combines the names of the leads assigned to each subteam.
               public DataTable GetSubteamsForMemberView()
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    S.Subteam_ID,
                    S.Subteam_Name,
                    S.Subteam_Description,
                    (
                        SELECT STRING_AGG(CONCAT(U.First_Name, ' ', U.Last_Name), ', ')
                        FROM [LEADS_SUBTEAM] L
                        JOIN [User] U
                            ON U.UserID = L.Member_ID
                        WHERE L.Subteam_ID = S.Subteam_ID
                          AND U.IsActive = 1
                    ) AS LeadNames
                FROM [SUBTEAM] S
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

        // DUAA: Retrieves the selected subteam details together with its parent team name.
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

        // DUAA: Retrieves active Subteam Leads assigned to the selected subteam.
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

        // DUAA: Retrieves active members of the selected subteam and displays each person's role.
        // DUAA: CASE with EXISTS checks whether the member is also listed in LEADS_SUBTEAM.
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

        // DUAA: Retrieves discussion pages associated with the selected subteam, including the creator name.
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

        // DUAA: Retrieves upcoming events created by leads of the selected subteam.
        // DUAA: TRY_CONVERT safely builds a date from the stored year, month, and day before comparing it with today.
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

        // DUAA: Retrieves documents attached to projects assigned to the selected subteam.
        // DUAA: The result includes project information and the name of the user who uploaded each document.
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



        /*
        // SQL Insert Query 
        // Adds a new timeline
        // Uses Query 7.4 (Adjusted)
        */

        public void sqlCommand_addEventToTimeline(
            int timelineId,
            string title,
            string? description,
            int day,
            int month,
            int year,
            int? memberId,
            int? adminId)
        {
            // DUAA: Added UPDLOCK and HOLDLOCK with a transaction to prevent duplicate Event_ID values during concurrent inserts.
            string query = @"
                DECLARE @NextEventID INT;
                SELECT @NextEventID = ISNULL(MAX(Event_ID), 0) + 1
                FROM [EVENT] WITH (UPDLOCK, HOLDLOCK);

                INSERT INTO [EVENT] (
                    Event_ID, Event_Title, Event_Description,
                    Event_Date_Day, Event_Date_Month, Event_Date_Year,
                    Member_ID, Admin_ID
                )
                VALUES (
                    @NextEventID, @Title, @Description,
                    @Day, @Month, @Year,
                    @MemberID, @AdminID
                );

                -- Link the event to its timeline
                INSERT INTO [TIMELINE_EVENT] (timeLine_ID, Event_ID)
                VALUES (@TimelineID, @NextEventID);
            ";

            try
            {
                // Open the connection
                _conn.Open();
                using SqlTransaction tx = _conn.BeginTransaction();

                // Create the SQL command & attach it to the transaction
                using SqlCommand sql_cmd = new SqlCommand(query, _conn, tx);

                // Attach all parameter values
                sql_cmd.Parameters.AddWithValue("@TimelineID", timelineId);
                sql_cmd.Parameters.AddWithValue("@Title", title);
                sql_cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                sql_cmd.Parameters.AddWithValue("@Day", day);
                sql_cmd.Parameters.AddWithValue("@Month", month);
                sql_cmd.Parameters.AddWithValue("@Year", year);
                sql_cmd.Parameters.AddWithValue("@MemberID", (object?)memberId ?? DBNull.Value);
                sql_cmd.Parameters.AddWithValue("@AdminID", (object?)adminId ?? DBNull.Value);

                // Execute the INSERT commands
                sql_cmd.ExecuteNonQuery();
                tx.Commit();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        /*
        // SQL Insert Query
        // Adds a new timeline to [TIMELINE]
        // Uses Query 7.4 (Adjusted)
        */
        //DUAA: 
        public void sqlCommand_addTimeline(
            string title,
            string? description,
            bool isVisible,
            int? memberId,
            int? adminId)
        {
            // DUAA: Added UPDLOCK and HOLDLOCK with a transaction to prevent duplicate timeLine_ID values during concurrent inserts.
            string query = @"
                DECLARE @NextTimelineID INT;
                SELECT @NextTimelineID = ISNULL(MAX(timeLine_ID), 0) + 1
                FROM [TIMELINE] WITH (UPDLOCK, HOLDLOCK);

                INSERT INTO [TIMELINE] (timeLine_ID, title, DESCRIPTION_, isVisible, member_ID, Admin_ID)
                VALUES (
                    @NextTimelineID,
                    @Title,
                    @Description,
                    @IsVisible,
                    @MemberID,
                    @AdminID
                );
            ";

            try
            {
                // Open the connection
                _conn.Open();
                using SqlTransaction tx = _conn.BeginTransaction();

                // Create the SQL command & attach it to the transaction
                using SqlCommand sql_cmd = new SqlCommand(query, _conn, tx);

                // Attach all parameter values
                sql_cmd.Parameters.AddWithValue("@Title", title);
                sql_cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                sql_cmd.Parameters.AddWithValue("@IsVisible", isVisible ? 1 : 0);
                sql_cmd.Parameters.AddWithValue("@MemberID", (object?)memberId ?? DBNull.Value);
                sql_cmd.Parameters.AddWithValue("@AdminID", (object?)adminId ?? DBNull.Value);

                // Execute the INSERT command
                sql_cmd.ExecuteNonQuery();
                tx.Commit();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }




        /*
        // SQL Update Query
        // Updates an existing timeline's title, description, and visibility
        // Uses Query 7.5 (Adjusted)
        */
        public void sqlCommand_updateTimeline(
            int timelineId,
            string title,
            string? description,
            bool isVisible)
        {
            string query = @"
                UPDATE [TIMELINE]
                SET title        = @Title,
                    DESCRIPTION_ = @Description,
                    isVisible    = @IsVisible
                WHERE timeLine_ID = @TimelineID;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your specific SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach all parameter values
                sql_cmd.Parameters.AddWithValue("@TimelineID", timelineId);
                sql_cmd.Parameters.AddWithValue("@Title", title);
                sql_cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                sql_cmd.Parameters.AddWithValue("@IsVisible", isVisible ? 1 : 0);

                // Execute the UPDATE command
                sql_cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }
        }



        /*
        // SQL Delete Query
        // Clears TASK.Timeline_ID, unlinks junction rows, and deletes a timeline by ID
        // Uses Query 7.6 (Adjusted)
        */
        public void sqlCommand_deleteTimeline(int timelineId)
        {
            string query = @"
                UPDATE [TASK] SET Timeline_ID = NULL WHERE Timeline_ID = @TimelineID;
                DELETE FROM [TIMELINE_EVENT]     WHERE timeLine_ID = @TimelineID;
                DELETE FROM [TIMELINE_MILESTONE] WHERE timeLine_ID = @TimelineID;
                DELETE FROM [TIMELINE]           WHERE timeLine_ID = @TimelineID;
            ";

            try
            {
                // Open the connection
                _conn.Open();
                using SqlTransaction tx = _conn.BeginTransaction();

                // Create the SQL command & attach it to the transaction
                using SqlCommand sql_cmd = new SqlCommand(query, _conn, tx);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@TimelineID", timelineId);

                // Execute the UPDATE and DELETE commands atomically
                sql_cmd.ExecuteNonQuery();
                tx.Commit();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }



        /*
        // SQL Retrieval Query
        // Returns a single timeline's details for the Timeline detail page
        // Uses Query 7.1a (Adjusted)
        */
        public DataTable sqlCommand_getTimelineById(int timelineId)
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT timeLine_ID, title, DESCRIPTION_, isVisible
                FROM [TIMELINE]
                WHERE timeLine_ID = @TimelineID;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your specific SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@TimelineID", timelineId);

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
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }

            return DT_name;
        }



        /*
        // SQL Retrieval Query
        // Returns all events linked to a specific timeline ordered chronologically
        // Uses Query 7.1a (Adjusted)
        */
        public DataTable sqlCommand_getEventsForTimeline(int timelineId)
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT
                    E.Event_ID,
                    E.Event_Title,
                    E.Event_Description,
                    E.Event_Date_Day,
                    E.Event_Date_Month,
                    E.Event_Date_Year
                FROM [TIMELINE_EVENT] TE
                JOIN [EVENT] E ON TE.Event_ID = E.Event_ID
                WHERE TE.timeLine_ID = @TimelineID
                ORDER BY E.Event_Date_Year ASC, E.Event_Date_Month ASC, E.Event_Date_Day ASC;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your specific SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@TimelineID", timelineId);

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
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }

            return DT_name;
        }



        /*
        // SQL Retrieval Query
        // Returns all milestones linked to a specific timeline ordered by target date
        // Uses Query 7.1b (Adjusted)
        */
        public DataTable sqlCommand_getMilestonesForTimeline(int timelineId)
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT
                    M.mileStone_ID,
                    M.title,
                    M.status_,
                    M.target_date,
                    M.DESCRIPTION_
                FROM [TIMELINE_MILESTONE] TM
                JOIN [MILESTONE] M ON TM.mileStone_ID = M.mileStone_ID
                WHERE TM.timeLine_ID = @TimelineID
                ORDER BY M.target_date ASC;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your specific SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@TimelineID", timelineId);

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
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }

            return DT_name;
        }



        /*
        // SQL Retrieval Query
        // Returns all tasks linked to a specific timeline ordered by due date
        // Uses Query 7.1c (Issue #19 A1)
        */
        public DataTable sqlCommand_getTasksForTimeline(int timelineId)
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT
                    T.Task_ID,
                    T.Task_Title,
                    T.Task_Description,
                    T.Task_Status,
                    T.Task_Priority,
                    T.T_Due_Date_Day,
                    T.T_Due_Date_Month,
                    T.T_Due_Date_Year,
                    S.Subteam_Name
                FROM [TASK] T
                LEFT JOIN [SUBTEAM] S ON T.Subteam_ID = S.Subteam_ID
                WHERE T.Timeline_ID = @TimelineID
                ORDER BY
                    CASE WHEN T.T_Due_Date_Year IS NULL THEN 1 ELSE 0 END,
                    T.T_Due_Date_Year ASC,
                    T.T_Due_Date_Month ASC,
                    T.T_Due_Date_Day ASC;
            ";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);
                sql_cmd.Parameters.AddWithValue("@TimelineID", timelineId);

                using SqlDataReader reader = sql_cmd.ExecuteReader();
                DT_name.Load(reader);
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

            return DT_name;
        }



        /*
        // SQL Delete Query
        // Unlinks an event from [TIMELINE_EVENT] and deletes it from [EVENT]
        // Uses Query 7.6 (Adjusted)
        */
        public void sqlCommand_deleteEvent(int eventId)
        {
            string query = @"
                DELETE FROM [TIMELINE_EVENT] WHERE Event_ID = @EventID;
                DELETE FROM [EVENT]          WHERE Event_ID = @EventID;
            ";

            try
            {
                // Open the connection
                _conn.Open();
                using SqlTransaction tx = _conn.BeginTransaction();

                // Create the SQL command & attach it to the transaction
                using SqlCommand sql_cmd = new SqlCommand(query, _conn, tx);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@EventID", eventId);

                // Execute the DELETE commands atomically
                sql_cmd.ExecuteNonQuery();
                tx.Commit();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        // ****Subteam Views Members & SubTeam Lead****
       
       // Get Active Members Not Currently in a Subteam (for Add Member Dropdown)
        public DataTable GetAvailableMembersForSubteam(int subteamID)
        {
            DataTable DT = new DataTable();

            string query = @"
                SELECT
                    U.UserID,
                    U.First_Name,
                    U.Last_Name,
                    U.Email
                FROM [MEMBER] M
                JOIN [User] U
                    ON M.UserID = U.UserID
                WHERE U.IsActive = 1
                  AND NOT EXISTS (
                      SELECT 1
                      FROM [BELONGS_TO] B
                      WHERE B.Subteam_ID = @Subteam_ID
                        AND B.Member_ID = M.UserID
                  )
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
                Console.WriteLine("Database Error in GetAvailableMembersForSubteam: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return DT;
        }


        // Add Existing Member to Subteam (Query 3.3)
        public bool AddMemberToSubteam(int subteamID, int memberID)
        {
            bool added = false;

            string query = @"
                IF NOT EXISTS (
                    SELECT 1
                    FROM [BELONGS_TO]
                    WHERE Subteam_ID = @Subteam_ID
                      AND Member_ID = @Member_ID
                )
                BEGIN
                    INSERT INTO [BELONGS_TO] (Subteam_ID, Member_ID)
                    VALUES (@Subteam_ID, @Member_ID);

                    SELECT 1;
                END
                ELSE
                BEGIN
                    SELECT 0;
                END;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);
                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);
                sql_cmd.Parameters.AddWithValue("@Member_ID", memberID);

                int result = Convert.ToInt32(sql_cmd.ExecuteScalar());
                added = result == 1;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error in AddMemberToSubteam: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return added;
        }

        // Remove Member from Subteam (Query 3.4)
        public bool RemoveMemberFromSubteam(int subteamID, int memberID)
        {
            bool removed = false;

            string query = @"
                DELETE FROM [LEADS_SUBTEAM]
                WHERE Subteam_ID = @Subteam_ID
                  AND Member_ID = @Member_ID;

                DELETE FROM [BELONGS_TO]
                WHERE Subteam_ID = @Subteam_ID
                  AND Member_ID = @Member_ID;";

            try
            {
                _conn.Open();
                using SqlTransaction tx = _conn.BeginTransaction();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn, tx);
                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);
                sql_cmd.Parameters.AddWithValue("@Member_ID", memberID);

                int rowsAffected = sql_cmd.ExecuteNonQuery();
                tx.Commit();
                removed = rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error in RemoveMemberFromSubteam: " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

    return removed;
}


        // ****Discussion Pages/ Discussion Page Commands****

        /*
        // SQL Retrieval Query
        // Returns all discussion pages with creator name and associated subteams
        // Uses Query 9.1 (Adjusted)
        */
        public DataTable sqlCommand_getDiscussionPages()
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT
                    DP.page_ID,
                    DP.title,
                    DP.topic,
                    DP.creation_date,
                    DP.User_ID,
                    ISNULL(U.First_Name + ' ' + U.Last_Name, 'Team Member') AS CreatedBy,
                    ISNULL(STRING_AGG(S.Subteam_Name, ', '), 'General') AS Subteams
                FROM [DISCUSSION_PAGE] DP
                LEFT JOIN [User] U ON DP.User_ID = U.UserID
                LEFT JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP ON DP.page_ID = SADP.page_ID
                LEFT JOIN [SUBTEAM] S ON SADP.Subteam_ID = S.Subteam_ID
                GROUP BY DP.page_ID, DP.title, DP.topic, DP.creation_date, DP.User_ID, U.First_Name, U.Last_Name
                ORDER BY DP.creation_date DESC, DP.page_ID DESC;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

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
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }

            return DT_name;
        }



      

        /*
        // SQL Insert Query
        // Creates a new discussion page and links it to one or more subteams
        // Uses Query 9.2 (Adjusted)
        */
      
          public bool sqlCommand_createDiscussionPage(string title, string topic, int? userId, List<int> subteamIds)
{
    var ids = (subteamIds ?? new List<int>()).Where(i => i > 0).Distinct().ToList();
    if (ids.Count == 0) return false;

    try
    {
        _conn.Open();
        using SqlTransaction tx = _conn.BeginTransaction();

        int pageId;
        using (var cmd = new SqlCommand(@"
            DECLARE @NextPageID INT;
            SELECT @NextPageID = ISNULL(MAX(page_ID), 0) + 1 FROM [DISCUSSION_PAGE] WITH (UPDLOCK, HOLDLOCK);

            INSERT INTO [DISCUSSION_PAGE] (page_ID, title, topic, creation_date, User_ID)
            VALUES (@NextPageID, @Title, @Topic, GETDATE(), @UserID);

            SELECT @NextPageID;", _conn, tx))
        {
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Topic", topic);
            cmd.Parameters.AddWithValue("@UserID", (object?)userId ?? DBNull.Value);
            pageId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        foreach (int subteamId in ids)
        {
            using var link = new SqlCommand(@"
                INSERT INTO [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (Subteam_ID, page_ID)
                VALUES (@SubteamID, @PageID);", _conn, tx);
            link.Parameters.AddWithValue("@SubteamID", subteamId);
            link.Parameters.AddWithValue("@PageID", pageId);
            link.ExecuteNonQuery();
        }

        tx.Commit();
        return true;
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error: " + ex.Message);
        return false;
    }
    finally
    {
        if (_conn.State == ConnectionState.Open) _conn.Close();
    }
}


        /*
        // SQL Update Query
        // Updates an existing discussion page's title and topic
        // Uses Query 9.3 (Adjusted)
        */
        public void sqlCommand_updateDiscussionPage(
            int pageId,
            string title,
            string topic,
            int userId,
            bool isAdmin)
        {
            string query = @"
                UPDATE [DISCUSSION_PAGE]
                SET title = @Title,
                    topic = @Topic
                WHERE page_ID = @PageID
                  AND (@IsAdmin = 1 OR User_ID = @UserID);
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach all parameter values
                sql_cmd.Parameters.AddWithValue("@PageID", pageId);
                sql_cmd.Parameters.AddWithValue("@Title", title);
                sql_cmd.Parameters.AddWithValue("@Topic", topic);
                sql_cmd.Parameters.AddWithValue("@UserID", userId);
                sql_cmd.Parameters.AddWithValue("@IsAdmin", isAdmin ? 1 : 0);

                // Execute the UPDATE command
                sql_cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }


        


        /*
        // SQL Delete Query
        // Deletes messages, unlinks subteams, and deletes a discussion page by ID
        // Uses Query 9.6 (Adjusted)
        */
       
        public bool sqlCommand_deleteDiscussionPage(int pageId)
{
    try
    {
        _conn.Open();
        using SqlTransaction tx = _conn.BeginTransaction();
        using SqlCommand cmd = new SqlCommand(@"
            DELETE FROM [MESSAGE] WHERE Page_ID = @PageID;
            DELETE FROM [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] WHERE page_ID = @PageID;
            DELETE FROM [DISCUSSION_PAGE] WHERE page_ID = @PageID;", _conn, tx);
        cmd.Parameters.AddWithValue("@PageID", pageId);
        cmd.ExecuteNonQuery();
        tx.Commit();
        return true;
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error: " + ex.Message);
        return false;
    }
    finally
    {
        if (_conn.State == ConnectionState.Open) _conn.Close();
    }
}


        /*
        // SQL Retrieval Query
        // Returns a single discussion page's details for the DiscussionPage chat view
        // Uses Query 9.1 (Adjusted)
        */
        public DataTable sqlCommand_getDiscussionPageById(int pageId)
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT
                    DP.page_ID,
                    DP.title,
                    DP.topic,
                    DP.creation_date,
                    DP.User_ID,
                    ISNULL(U.First_Name + ' ' + U.Last_Name, 'Team Member') AS CreatedBy,
                    ISNULL(STRING_AGG(S.Subteam_Name, ', '), 'General') AS Subteams
                FROM [DISCUSSION_PAGE] DP
                LEFT JOIN [User] U ON DP.User_ID = U.UserID
                LEFT JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP ON DP.page_ID = SADP.page_ID
                LEFT JOIN [SUBTEAM] S ON SADP.Subteam_ID = S.Subteam_ID
                WHERE DP.page_ID = @PageID
                GROUP BY DP.page_ID, DP.title, DP.topic, DP.creation_date, DP.User_ID, U.First_Name, U.Last_Name;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@PageID", pageId);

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
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }

            return DT_name;
        }



        /*
        // SQL Retrieval Query
        // Returns all messages posted in a discussion page ordered chronologically
        // Uses Query 9.4 (Adjusted)
        */
        public DataTable sqlCommand_getMessagesForPage(int pageId)
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT
                    M.msg_ID,
                    M.Content,
                    M.post_date,
                    M.User_ID,
                    U.Username,
                    U.First_Name + ' ' + U.Last_Name AS SenderName
                FROM [MESSAGE] M
                JOIN [User] U ON M.User_ID = U.UserID
                WHERE M.Page_ID = @PageID
                ORDER BY M.post_date ASC, M.msg_ID ASC;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@PageID", pageId);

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
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }

            return DT_name;
        }



        /*
        // SQL Insert Query
        // Posts a new message to a discussion page
        // Uses Query 9.5 (Adjusted)
        */
        public void sqlCommand_postMessage(
            int pageId,
            int userId,
            string content)
        {
            string query = @"
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    DECLARE @NextMsgID INT;

    SELECT @NextMsgID = ISNULL(MAX(msg_ID), 0) + 1
    FROM [MESSAGE] WITH (UPDLOCK, HOLDLOCK);

    INSERT INTO [MESSAGE] (msg_ID, Content, post_date, User_ID, Page_ID)
    VALUES (@NextMsgID, @Content, GETDATE(), @UserID, @PageID);

    COMMIT TRANSACTION;
";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach all parameter values
                sql_cmd.Parameters.AddWithValue("@Content", content);
                sql_cmd.Parameters.AddWithValue("@UserID", userId);
                sql_cmd.Parameters.AddWithValue("@PageID", pageId);

                // Execute the INSERT command
                sql_cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }
        }



        /*
        // SQL Update Query
        // Edits the content of an existing message
        // Uses Query 9.5 (Adjusted)
        */
        public void sqlCommand_updateMessage(
            int msgId,
            string content,
            int userId,
            bool isAdmin)
        {
            string query = @"
                UPDATE [MESSAGE]
                SET Content = @Content
                WHERE msg_ID = @MsgID
                  AND (@IsAdmin = 1 OR User_ID = @UserID);
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach all parameter values
                sql_cmd.Parameters.AddWithValue("@MsgID", msgId);
                sql_cmd.Parameters.AddWithValue("@Content", content);
                sql_cmd.Parameters.AddWithValue("@UserID", userId);
                sql_cmd.Parameters.AddWithValue("@IsAdmin", isAdmin ? 1 : 0);

                // Execute the UPDATE command
                sql_cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }



        /*
        // SQL Delete Query
        // Deletes a message from [MESSAGE] by ID
        // Uses Query 9.5 (Adjusted)
        */
        public void sqlCommand_deleteMessage(int msgId, int userId, bool isAdmin)
        {
            string query = @"
                DELETE FROM [MESSAGE]
                WHERE msg_ID = @MsgID
                  AND (@IsAdmin = 1 OR User_ID = @UserID);
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter values
                sql_cmd.Parameters.AddWithValue("@MsgID", msgId);
                sql_cmd.Parameters.AddWithValue("@UserID", userId);
                sql_cmd.Parameters.AddWithValue("@IsAdmin", isAdmin ? 1 : 0);

                // Execute the DELETE command
                sql_cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                // Close the connection regardless of whether an exception occurred
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }



        /*
        // SQL Retrieval Query
        // Returns active members and leads belonging to the subteam(s) associated with a discussion page
        // Uses Query 3.2 (Adjusted)
        */
        // DUAA: Retrieves the active users who should appear in the members panel of a discussion page.
        // DUAA: Admins are included even when they are not assigned to one of the page's associated subteams.
        // DUAA: The CASE expression gives Admin priority, then checks for Subteam Lead, otherwise labels the user Member.
        public DataTable sqlCommand_getGroupChatMembers(int pageId)
        {
            DataTable DT_name = new DataTable();
            // DUAA: Issue #7 fix - include Admin accounts in the discussion members panel.
            string query = @"
    SELECT DISTINCT
        U.UserID,
        U.First_Name + ' ' + U.Last_Name AS FullName,
        CASE  
            WHEN EXISTS (
                SELECT 1
                FROM [Admin] A
                WHERE A.UserID = U.UserID
            ) THEN 'Admin'

            WHEN EXISTS (
                SELECT 1
                FROM [LEADS_SUBTEAM] LS
                JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] S2
                    ON LS.Subteam_ID = S2.Subteam_ID
                WHERE LS.Member_ID = U.UserID
                  AND S2.page_ID = @PageID
            ) THEN 'Subteam Lead'

            ELSE 'Member'
        END AS MemberRole

    FROM [User] U

    WHERE U.IsActive = 1
      AND (
          EXISTS (
              SELECT 1
              FROM [BELONGS_TO] B
              JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP
                  ON B.Subteam_ID = SADP.Subteam_ID
              WHERE B.Member_ID = U.UserID
                AND SADP.page_ID = @PageID
          )

          OR EXISTS (
              SELECT 1
              FROM [LEADS_SUBTEAM] LS
              JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP
                  ON LS.Subteam_ID = SADP.Subteam_ID
              WHERE LS.Member_ID = U.UserID
                AND SADP.page_ID = @PageID
          )

          OR EXISTS (
              SELECT 1
              FROM [Admin] A
              WHERE A.UserID = U.UserID
          )
      )

    ORDER BY FullName ASC;
";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@PageID", pageId);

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
                // Close the connection regardless of whether an exception occurred
                _conn.Close();
            }

            return DT_name;
        }
        // SALMA'S METHODS
        // ============================================================

        public DataTable SignIn_CheckLogin(string username, string password)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT U.UserID, U.Username, U.First_Name, U.Last_Name, U.Password_,
                    CASE
                        WHEN A.UserID IS NOT NULL THEN 'Admin'
                        WHEN EXISTS (SELECT 1 FROM [LEADS_SUBTEAM] L WHERE L.Member_ID = U.UserID) THEN 'Subteam Lead'
                        WHEN M.UserID IS NOT NULL THEN 'Member'
                        ELSE 'Unknown'
                    END AS UserRole
                FROM [User] U
                LEFT JOIN [Admin]  A ON U.UserID = A.UserID
                LEFT JOIN [MEMBER] M ON U.UserID = M.UserID
                               WHERE U.Username = @Username AND U.IsActive = 1";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@Username", username);
             
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }

            // the hash can't be compared in SQL, so we check it here
            if (dt.Rows.Count > 0 && !PasswordMatches(username, dt.Rows[0]["Password_"].ToString()!, password))
                dt.Clear();

            return dt;
        }

        // checks a typed password against the saved hash
        private static bool PasswordMatches(string username, string savedHash, string password)
        {
            try
            {
                var result = new PasswordHasher<string>().VerifyHashedPassword(username, savedHash, password);
                return result != PasswordVerificationResult.Failed;
            }
            catch (FormatException) { return false; } // saved value is not a hash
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

        // only Completed milestones, and the ones with no date come last (issue 23)
        public DataTable History_GetMilestones(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            string query = @"SELECT mileStone_ID, title, status_, target_date, DESCRIPTION_
                             FROM [MILESTONE]
                             WHERE status_ = 'Completed'
                             AND (target_date BETWEEN @StartDate AND @EndDate OR target_date IS NULL)
                             ORDER BY CASE WHEN target_date IS NULL THEN 1 ELSE 0 END, target_date ASC";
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
        

        // TEAM MEMBERS PAGE (queries 3.1a + 3.1b)
        // searchBy = "name" or "subteam", searchTerm = "" shows everyone
        // ============================================================


        // DUAA: Issue #5 fix - use EXISTS for subteam filtering so the main joins still return every subteam for the member.
        // DUAA: Retrieves active team members and combines each member's subteam names and visible projects.
        // DUAA: Name search filters by the member's full name; subteam search checks whether the member belongs to a matching subteam.
        // DUAA: The EXISTS filter uses separate aliases (B3 and S3), leaving the main LEFT JOINs unfiltered.
        // DUAA: This allows STRING_AGG to display all subteams for a matching member, not only the subteam used by the search.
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
                      JOIN [SUBTEAM_WORKS_ON_PROJECT] W
                          ON B2.Subteam_ID = W.Subteam_ID
                      WHERE B2.Member_ID = U.UserID
                  )
            ), 'None') AS Projects

        FROM [User] U
        JOIN [MEMBER] M
            ON U.UserID = M.UserID

        LEFT JOIN [BELONGS_TO] B
            ON M.UserID = B.Member_ID

        LEFT JOIN [SUBTEAM] S
            ON B.Subteam_ID = S.Subteam_ID

        WHERE U.IsActive = 1
          AND (
                @SearchTerm = ''

             OR (@SearchBy = 'name'
                 AND (U.First_Name + ' ' + U.Last_Name)
                     LIKE '%' + @SearchTerm + '%')

             OR (@SearchBy = 'subteam'
                 AND EXISTS (
                     SELECT 1
                     FROM [BELONGS_TO] B3
                     JOIN [SUBTEAM] S3
                         ON B3.Subteam_ID = S3.Subteam_ID
                     WHERE B3.Member_ID = U.UserID
                       AND S3.Subteam_Name LIKE '%' + @SearchTerm + '%'
                 ))
          )

        GROUP BY U.UserID, U.First_Name, U.Last_Name
        ORDER BY U.First_Name, U.Last_Name;
    ";

            try
            {
                _conn.Open();

                using SqlCommand cmd = new SqlCommand(query, _conn);

                cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? "");
                cmd.Parameters.AddWithValue("@SearchBy", searchBy ?? "name");

                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error: " + ex.Message);
            }
            finally
            {
                _conn.Close();
            }

            return dt;
        }

        // ============================================================
        // GALLERY PAGE (query 8.5)
        // ============================================================


        public DataTable GetGalleryPhotos(bool publicOnly)
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT Document_ID, Document_Filename, Document_FilePath,
               D_Upload_Date_Day, D_Upload_Date_Month, D_Upload_Date_Year
        FROM [DOCUMENT]
        WHERE Document_Type = 'Gallery' AND (@PublicOnly = 0 OR IsVisible = 1)
        ORDER BY D_Upload_Date_Year DESC, D_Upload_Date_Month DESC, D_Upload_Date_Day DESC;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@PublicOnly", publicOnly);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }







        //Salma

        // SUBMISSION FEEDBACK PAGE
        public DataTable Feedback_GetSubmissions(int leadId)
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT D.Document_ID, D.Document_Filename, T.Task_Title, F.Comment, F.Rating
        FROM [LEADS_SUBTEAM] L
        JOIN [TASK] T ON T.Subteam_ID = L.Subteam_ID
        JOIN [TASK_DOCUMENT] TD ON TD.Task_ID = T.Task_ID
        JOIN [DOCUMENT] D ON D.Document_ID = TD.Document_ID
        LEFT JOIN [FEEDBACK] F ON F.Document_ID = D.Document_ID
        WHERE L.Member_ID = @LeadID
        ORDER BY D.Document_ID DESC;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@LeadID", leadId);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }

        public void Feedback_Add(int documentId, int leadId, string comment, int rating)
        {
            // Saves only if this lead leads the subteam that owns the task
            string query = @"
        INSERT INTO [FEEDBACK] (Feedback_ID, Comment, Rating, feedback_date, UserID, Document_ID)
        SELECT (SELECT ISNULL(MAX(Feedback_ID), 0) + 1 FROM [FEEDBACK] WITH (UPDLOCK, HOLDLOCK)),
               @Comment, @Rating, GETDATE(), @LeadID, @DocumentID
        WHERE EXISTS (
            SELECT 1
            FROM [TASK_DOCUMENT] TD
            JOIN [TASK] T ON T.Task_ID = TD.Task_ID
            JOIN [LEADS_SUBTEAM] L ON L.Subteam_ID = T.Subteam_ID
            WHERE TD.Document_ID = @DocumentID AND L.Member_ID = @LeadID);";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@DocumentID", documentId);
                cmd.Parameters.AddWithValue("@LeadID", leadId);
                cmd.Parameters.AddWithValue("@Comment", comment ?? "");
                cmd.Parameters.AddWithValue("@Rating", rating);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
        }





        // MANAGE USERS PAGE
        public DataTable Users_GetAll()
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT U.UserID, U.Username, U.First_Name, U.Last_Name, U.Email, U.IsActive,
               CASE WHEN A.UserID IS NOT NULL THEN 'Admin' ELSE 'Member' END AS UserType
        FROM [User] U
        LEFT JOIN [Admin] A ON A.UserID = U.UserID
        ORDER BY U.UserID;";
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

        public bool Users_Create(string username, string firstName, string lastName,
                                 string password, string email, bool isAdmin)
        {
            // XACT_ABORT undoes both inserts if either one fails
            string query = @"
        SET XACT_ABORT ON;
        BEGIN TRANSACTION;
        DECLARE @NewID INT = (SELECT ISNULL(MAX(UserID), 0) + 1 FROM [User] WITH (UPDLOCK, HOLDLOCK));

        INSERT INTO [User] (UserID, Username, First_Name, Last_Name, Password_, IsActive, Email)
        VALUES (@NewID, @Username, @FirstName, @LastName, @Password, 1, @Email);

        IF @IsAdmin = 1
            INSERT INTO [Admin] (UserID, Appointment_Date) VALUES (@NewID, GETDATE());
        ELSE
            INSERT INTO [MEMBER] (UserID, Team_join_date) VALUES (@NewID, GETDATE());

        COMMIT TRANSACTION;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@FirstName", firstName);
                cmd.Parameters.AddWithValue("@LastName", lastName);
                cmd.Parameters.AddWithValue("@Password", new PasswordHasher<string>().HashPassword(username, password));
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@IsAdmin", isAdmin);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); return false; }
            finally { _conn.Close(); }
        }

        public void Users_SetActive(int userId, bool isActive)
        {
            string query = "UPDATE [User] SET IsActive = @IsActive WHERE UserID = @UserID;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@IsActive", isActive);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
        }



        //Salma



        // MANAGE MILESTONES PAGE
        public DataTable Milestones_GetAll()
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT mileStone_ID, title, status_, target_date, DESCRIPTION_
        FROM [MILESTONE]
        ORDER BY target_date;";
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

        public bool Milestones_Create(string title, string status, DateTime? targetDate, string? description,
                                      int adminId, int timelineId, int projectId)
        {
            string query = @"
        SET XACT_ABORT ON;
        BEGIN TRANSACTION;
        DECLARE @NewID INT = (SELECT ISNULL(MAX(mileStone_ID), 0) + 1 FROM [MILESTONE] WITH (UPDLOCK, HOLDLOCK));

        INSERT INTO [MILESTONE] (mileStone_ID, title, status_, target_date, DESCRIPTION_, Admin_ID)
        VALUES (@NewID, @Title, @Status, @Date, @Description, @AdminID);

        IF @TimelineID > 0
            INSERT INTO [TIMELINE_MILESTONE] (timeLine_ID, mileStone_ID) VALUES (@TimelineID, @NewID);
        IF @ProjectID > 0
            INSERT INTO [MILESTONE_PROJECT] (mileStone_ID, Project_ID) VALUES (@NewID, @ProjectID);

        COMMIT TRANSACTION;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Date", (object?)targetDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AdminID", adminId);
                cmd.Parameters.AddWithValue("@TimelineID", timelineId);
                cmd.Parameters.AddWithValue("@ProjectID", projectId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); return false; }
            finally { _conn.Close(); }
        }

        public void Milestones_Update(int id, string title, string status, DateTime? targetDate, string? description)
        {
            string query = @"
        UPDATE [MILESTONE]
        SET title = @Title, status_ = @Status, target_date = @Date, DESCRIPTION_ = @Description
        WHERE mileStone_ID = @ID;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Date", (object?)targetDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
        }

        public void Milestones_Delete(int id)
        {
            // Remove the links first, then the milestone
            string query = @"
        SET XACT_ABORT ON;
        BEGIN TRANSACTION;
        DELETE FROM [TIMELINE_MILESTONE] WHERE mileStone_ID = @ID;
        DELETE FROM [MILESTONE_PROJECT] WHERE mileStone_ID = @ID;
        DELETE FROM [MILESTONE] WHERE mileStone_ID = @ID;
        COMMIT TRANSACTION;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
        }






        // MANAGE VISIBILITY PAGE
        public DataTable Visibility_GetAll()
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT 'Photo' AS ItemType, Document_ID AS ItemID, Document_Filename AS ItemName, IsVisible
        FROM [DOCUMENT] WHERE Document_Type = 'Gallery'
        UNION ALL
        SELECT 'Event', Event_ID, Event_Title, IsVisible FROM [EVENT]
        UNION ALL
        SELECT 'Achievement', Achievement_ID, Title, IsVisible FROM [ACHIEVEMENT];";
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

        public void Visibility_Set(string itemType, int itemId, bool isVisible)
        {
            string query = @"
        IF @Type = 'Photo' UPDATE [DOCUMENT] SET IsVisible = @Visible WHERE Document_ID = @ID AND Document_Type = 'Gallery';
        IF @Type = 'Event' UPDATE [EVENT] SET IsVisible = @Visible WHERE Event_ID = @ID;
        IF @Type = 'Achievement' UPDATE [ACHIEVEMENT] SET IsVisible = @Visible WHERE Achievement_ID = @ID;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@Type", itemType);
                cmd.Parameters.AddWithValue("@ID", itemId);
                cmd.Parameters.AddWithValue("@Visible", isVisible);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
        }













        // SPONSORS PAGE
        public DataTable GetSponsors()
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT S.Sponsor_Name, S.Sponsor_Type, S.Sponsor_Description,
               C.Contract_Details
        FROM [SPONSOR] S
        LEFT JOIN [SPONSOR_CONTRIBUTION] C ON C.Sponsor_ID = S.Sponsor_ID
        ORDER BY S.Sponsor_Name;";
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
        public DataTable GetEvents(bool publicOnly)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    Event_ID,
                    Event_Title,
                    Event_Description,
                    TRY_CONVERT(DATE, CONCAT(Event_Date_Year, '-', Event_Date_Month, '-', Event_Date_Day)) AS Event_Date
                FROM [EVENT]
                WHERE (@PublicOnly = 0 OR IsVisible = 1)
                ORDER BY Event_Date_Year ASC, Event_Date_Month ASC, Event_Date_Day ASC;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@PublicOnly", publicOnly);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex) { Console.WriteLine("Database Error: " + ex.Message); }
            finally { _conn.Close(); }
            return dt;
        }




//TEMP FOR RUNNING
        public DataTable Tasks_GetByMember(int memberId)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    T.Task_ID,
                    T.Task_Title,
                    T.Task_Status,
                    T.Task_Priority,
                    T.T_Due_Date_Day,
                    T.T_Due_Date_Month,
                    T.T_Due_Date_Year,
                    P.Project_Name,
                    S.Subteam_Name
                FROM [TASK] T
                JOIN [MEMBER_WORKS_ON_TASK] MWT ON T.Task_ID    = MWT.Task_ID
                JOIN [PROJECT] P                ON T.Project_ID = P.Project_ID
                JOIN [SUBTEAM] S                ON T.Subteam_ID = S.Subteam_ID
                WHERE MWT.Member_ID = @MemberID
              ORDER BY
                    CASE WHEN T.T_Due_Date_Year IS NULL THEN 1 ELSE 0 END,
                    T.T_Due_Date_Year ASC, T.T_Due_Date_Month ASC, T.T_Due_Date_Day ASC;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@MemberID", memberId);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Tasks_GetByMember): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return dt;
        }

        // ============================================================
        // TASKS DASHBOARD (leader / admin view on the Tasks page)
        // One row per subteam: total, completed, in progress, pending, overdue.
        // Admin sees every subteam; a Subteam Lead sees only the subteams they lead.
        // ============================================================
        public DataTable Tasks_GetDashboardStats(int memberId, bool isAdmin)
        {
            DataTable dt = new DataTable();
            string query = @"
        SELECT
            S.Subteam_ID,
            S.Subteam_Name,
            COUNT(T.Task_ID) AS Total_Tasks,
            SUM(CASE WHEN T.Task_Status = 'Completed'   THEN 1 ELSE 0 END) AS Completed_Tasks,
            SUM(CASE WHEN T.Task_Status = 'In Progress' THEN 1 ELSE 0 END) AS InProgress_Tasks,
            SUM(CASE WHEN T.Task_ID IS NOT NULL
                      AND ISNULL(T.Task_Status, 'Pending') NOT IN ('Completed', 'In Progress')
                     THEN 1 ELSE 0 END) AS Pending_Tasks,
            SUM(CASE WHEN ISNULL(T.Task_Status, '') <> 'Completed'
                      AND TRY_CONVERT(DATE, CONCAT(T.T_Due_Date_Year,
                              RIGHT('0' + CAST(T.T_Due_Date_Month AS VARCHAR(2)), 2),
                              RIGHT('0' + CAST(T.T_Due_Date_Day   AS VARCHAR(2)), 2)), 112)
                          < CAST(GETDATE() AS DATE)
                     THEN 1 ELSE 0 END) AS Overdue_Tasks
        FROM [SUBTEAM] S
        LEFT JOIN [TASK] T ON T.Subteam_ID = S.Subteam_ID
        WHERE @IsAdmin = 1
           OR S.Subteam_ID IN (SELECT LS.Subteam_ID
                               FROM [LEADS_SUBTEAM] LS
                               WHERE LS.Member_ID = @MemberID)
        GROUP BY S.Subteam_ID, S.Subteam_Name
        ORDER BY S.Subteam_Name;";
            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@MemberID", memberId);
                cmd.Parameters.AddWithValue("@IsAdmin", isAdmin ? 1 : 0);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Tasks_GetDashboardStats): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return dt;
        }

        public void Task_UpdateStatus(int taskId, string newStatus)
        {
            string query = @"
                UPDATE [TASK]
                SET Task_Status = @Status
                WHERE Task_ID = @TaskID;";

            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@TaskID", taskId);
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Task_UpdateStatus): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public DataTable TasksList_GetBySubteam(int subteamId)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    T.Task_ID,
                    T.Task_Title,
                    T.Task_Description,
                    T.Task_Deliverables,
                    T.Task_Status,
                    T.Task_Priority,
                    T.T_Due_Date_Day,
                    T.T_Due_Date_Month,
                    T.T_Due_Date_Year,
                    ISNULL((
                        SELECT STRING_AGG(U.First_Name + ' ' + U.Last_Name, ', ')
                        FROM [MEMBER_WORKS_ON_TASK] MWT
                        JOIN [User] U ON MWT.Member_ID = U.UserID
                        WHERE MWT.Task_ID = T.Task_ID
                    ), 'Unassigned') AS AssignedTo,
                    ISNULL((
                       SELECT STRING_AGG(CAST(MWT2.Member_ID AS VARCHAR(10)), ',')
                       FROM [MEMBER_WORKS_ON_TASK] MWT2
                      WHERE MWT2.Task_ID = T.Task_ID
                   ), '') AS AssignedIds
                FROM [TASK] T
                WHERE T.Subteam_ID = @SubteamID
               ORDER BY
                 CASE WHEN T.T_Due_Date_Year IS NULL THEN 1 ELSE 0 END,
                    T.T_Due_Date_Year ASC, T.T_Due_Date_Month ASC, T.T_Due_Date_Day ASC;";

            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@SubteamID", subteamId);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (TasksList_GetBySubteam): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return dt;
        }

      

        public DataTable Task_GetDetails(int taskId)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    T.Task_ID,
                    T.Subteam_ID,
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
                    T.T_Due_Date_Year,
                    P.Project_Name,
                    S.Subteam_Name,
                    ISNULL(L.First_Name + ' ' + L.Last_Name, 'N/A') AS AssignedByLead
                FROM [TASK] T
                JOIN [PROJECT] P ON T.Project_ID = P.Project_ID
                JOIN [SUBTEAM] S ON T.Subteam_ID = S.Subteam_ID
                LEFT JOIN [User] L ON T.Lead_Member_ID = L.UserID
                WHERE T.Task_ID = @TaskID;";

            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@TaskID", taskId);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Task_GetDetails): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return dt;
        }

       public DataTable Task_GetSubmissions(int taskId)
{
    DataTable dt = new DataTable();
    string query = @"
        SELECT
            D.Document_ID,
            D.Document_Filename,
            D.Document_FilePath,
            D.D_Upload_Date_Day,
            D.D_Upload_Date_Month,
            D.D_Upload_Date_Year,
            ISNULL(UP.First_Name + ' ' + UP.Last_Name, '') AS UploaderName,
            F.Feedback_ID,
            F.Comment,
            F.Rating,
            ISNULL(U.First_Name + ' ' + U.Last_Name, '') AS ReviewedBy
        FROM [TASK_DOCUMENT] TD
        JOIN [DOCUMENT] D ON TD.Document_ID = D.Document_ID
        LEFT JOIN [User] UP    ON D.User_ID     = UP.UserID
        LEFT JOIN [FEEDBACK] F ON D.Document_ID = F.Document_ID
        LEFT JOIN [User] U     ON F.UserID      = U.UserID
        WHERE TD.Task_ID = @TaskID
          AND D.Document_Type = 'Submission'
        ORDER BY D.Document_ID DESC;";

    try
    {
        _conn.Open();
        using SqlCommand cmd = new SqlCommand(query, _conn);
        cmd.Parameters.AddWithValue("@TaskID", taskId);
        using SqlDataReader reader = cmd.ExecuteReader();
        dt.Load(reader);
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error (Task_GetSubmissions): " + ex.Message);
    }
    finally
    {
        if (_conn.State == ConnectionState.Open)
            _conn.Close();
    }

    return dt;
}

      public bool Task_SubmitDocument(int taskId, int userId, string fileName, string filePath)
{
    string ext = System.IO.Path.GetExtension(fileName).TrimStart('.');
    if (string.IsNullOrWhiteSpace(ext)) ext = "file";

    string query = @"
        DECLARE @NextDocID INT;
        SELECT @NextDocID = ISNULL(MAX(Document_ID), 0) + 1 FROM [DOCUMENT] WITH (UPDLOCK, HOLDLOCK);

        INSERT INTO [DOCUMENT] (
            Document_ID, Document_Filename, Document_FilePath, Document_Type,
            Document_Fileformat, D_Upload_Date_Day, D_Upload_Date_Month, D_Upload_Date_Year, [User_ID]
        )
        VALUES (
            @NextDocID, @Filename, @FilePath, 'Submission',
            @Format, DAY(GETDATE()), MONTH(GETDATE()), YEAR(GETDATE()), @UserID
        );

        INSERT INTO [TASK_DOCUMENT] (Task_ID, Document_ID)
        VALUES (@TaskID, @NextDocID);";

    try
    {
        _conn.Open();
        using SqlTransaction tx = _conn.BeginTransaction();
        using SqlCommand cmd = new SqlCommand(query, _conn, tx);
        cmd.Parameters.AddWithValue("@Filename", fileName);
        cmd.Parameters.AddWithValue("@FilePath", string.IsNullOrWhiteSpace(filePath) ? (object)DBNull.Value : filePath);
        cmd.Parameters.AddWithValue("@Format", ext);
        cmd.Parameters.AddWithValue("@UserID", userId);
        cmd.Parameters.AddWithValue("@TaskID", taskId);
        cmd.ExecuteNonQuery();
        tx.Commit();
        return true;
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error (Task_SubmitDocument): " + ex.Message);
        return false;
    }
    finally
    {
        if (_conn.State == ConnectionState.Open) _conn.Close();
    }
}
        public DataTable Task_GetAssistanceRequests(int taskId)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    AR.Request_ID,
                    AR.Title,
                    AR.Description,
                    AR.Status,
                    AR.feedback_date,
                    AR.Response,
                    AR.Response_Date,
                    U.First_Name + ' ' + U.Last_Name AS RequestedBy
                FROM [ASSISTANCE_REQUEST] AR
                JOIN [User] U ON AR.UserID = U.UserID
                WHERE AR.Task_ID = @TaskID
                ORDER BY AR.Request_ID DESC;";

            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@TaskID", taskId);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Task_GetAssistanceRequests): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return dt;
        }


        public void Task_RequestAssistance(int taskId, int userId, string title, string description)
        {
            // DUAA: Added UPDLOCK and HOLDLOCK to prevent duplicate Request_ID values during concurrent inserts.
            string query = @"
                DECLARE @NextReqID INT;
                SELECT @NextReqID = ISNULL(MAX(Request_ID), 0) + 1
                FROM [ASSISTANCE_REQUEST] WITH (UPDLOCK, HOLDLOCK);

        INSERT INTO [ASSISTANCE_REQUEST] (Request_ID, Title, Description, Status, feedback_date, UserID, Task_ID)
        VALUES (@NextReqID, @Title, @Description, 'Pending', GETDATE(), @UserID, @TaskID);";

            try
            {
                _conn.Open();
                using SqlTransaction tx = _conn.BeginTransaction();

                using SqlCommand cmd = new SqlCommand(query, _conn, tx);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@TaskID", taskId);
                cmd.ExecuteNonQuery();
                tx.Commit();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Task_RequestAssistance): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public int Task_CreateDiscussion(int taskId, int userId, string title, string description)
{
    int newPageId = 0;
    string query = @"
        DECLARE @SubteamID INT = (SELECT Subteam_ID FROM [TASK] WHERE Task_ID = @TaskID);
        IF @SubteamID IS NULL
        BEGIN
            SELECT 0;
            RETURN;
        END;

        DECLARE @NextPageID INT;
        SELECT @NextPageID = ISNULL(MAX(page_ID), 0) + 1 FROM [DISCUSSION_PAGE] WITH (UPDLOCK, HOLDLOCK);

        INSERT INTO [DISCUSSION_PAGE] (page_ID, title, topic, creation_date, User_ID)
        VALUES (@NextPageID, @Title, @Topic, GETDATE(), @UserID);

        INSERT INTO [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (Subteam_ID, page_ID)
        VALUES (@SubteamID, @NextPageID);

        SELECT @NextPageID;";

    try
    {
        _conn.Open();
        using SqlTransaction tx = _conn.BeginTransaction();
        using SqlCommand cmd = new SqlCommand(query, _conn, tx);
        cmd.Parameters.AddWithValue("@TaskID", taskId);
        cmd.Parameters.AddWithValue("@Title", title);
        cmd.Parameters.AddWithValue("@Topic", string.IsNullOrWhiteSpace(description) ? title : description);
        cmd.Parameters.AddWithValue("@UserID", userId);
        newPageId = Convert.ToInt32(cmd.ExecuteScalar());
        tx.Commit();
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error (Task_CreateDiscussion): " + ex.Message);
        newPageId = 0;
    }
    finally
    {
        if (_conn.State == ConnectionState.Open) _conn.Close();
    }
    return newPageId;
}
        
        public DataTable Subteam_GetLeads()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    S.Subteam_ID,
                    S.Subteam_Name,
                    U.UserID AS Member_ID,
                    U.First_Name + ' ' + U.Last_Name AS LeadName,
                    U.Email
                FROM [SUBTEAM] S
                LEFT JOIN [LEADS_SUBTEAM] L ON S.Subteam_ID = L.Subteam_ID
                LEFT JOIN [User] U          ON L.Member_ID  = U.UserID AND U.IsActive = 1
                ORDER BY S.Subteam_Name ASC;";

            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Subteam_GetLeads): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return dt;
        }
        public void Subteam_RemoveLead(int subteamId, int memberId)
        {
            string query = @"
                DELETE FROM [LEADS_SUBTEAM]
                WHERE Subteam_ID = @SubteamID
                  AND Member_ID  = @MemberID;";

            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@SubteamID", subteamId);
                cmd.Parameters.AddWithValue("@MemberID", memberId);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Subteam_RemoveLead): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }

        public DataTable Subteam_GetLeads(int subteamId)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT
                    U.UserID,
                    U.First_Name + ' ' + U.Last_Name AS FullName,
                    U.Email,
                    ISNULL(U.Major, '') AS Major,
                    M.Team_join_date,
                    ISNULL(U.IsActive, 1) AS IsActive
                FROM [LEADS_SUBTEAM] L
                JOIN [User] U          ON L.Member_ID = U.UserID
                LEFT JOIN [MEMBER] M   ON U.UserID    = M.UserID
                WHERE L.Subteam_ID = @SubteamID
                  AND U.IsActive = 1
                ORDER BY U.First_Name ASC, U.Last_Name ASC;";

            try
            {
                _conn.Open();
                using SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.Parameters.AddWithValue("@SubteamID", subteamId);
                using SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database Error (Subteam_GetLeads): " + ex.Message);
            }
            finally
            {
                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }

            return dt;
        }


       public bool Subteam_AssignOrEditLead(int subteamId, int memberId)
{
    bool saved = false;
    string query = @"
        SET NOCOUNT ON;
        IF EXISTS (SELECT 1 FROM [MEMBER] M
                   JOIN [User] U ON U.UserID = M.UserID
                   WHERE M.UserID = @MemberID AND U.IsActive = 1)
           AND EXISTS (SELECT 1 FROM [SUBTEAM] WHERE Subteam_ID = @SubteamID)
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM [BELONGS_TO]
                           WHERE Subteam_ID = @SubteamID AND Member_ID = @MemberID)
                INSERT INTO [BELONGS_TO] (Subteam_ID, Member_ID)
                VALUES (@SubteamID, @MemberID);

            DELETE FROM [LEADS_SUBTEAM] WHERE Subteam_ID = @SubteamID;

            INSERT INTO [LEADS_SUBTEAM] (Subteam_ID, Member_ID)
            VALUES (@SubteamID, @MemberID);

            SELECT 1;
        END
        ELSE
            SELECT 0;";

    try
    {
        _conn.Open();
        using SqlTransaction transaction = _conn.BeginTransaction(IsolationLevel.Serializable);
        using SqlCommand cmd = new SqlCommand(query, _conn, transaction);
        cmd.Parameters.AddWithValue("@SubteamID", subteamId);
        cmd.Parameters.AddWithValue("@MemberID", memberId);
        saved = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        transaction.Commit();
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error in Subteam_AssignOrEditLead: " + ex.Message);
    }
    finally
    {
        if (_conn.State == ConnectionState.Open)
            _conn.Close();
    }

    return saved;
}
       // uppp
       private void SyncTaskAssignees(SqlTransaction tx, int taskId, List<int> memberIds)
      {
      var ids = (memberIds ?? new List<int>()).Where(i => i > 0).Distinct().ToList();

      // الـ ids أرقام int فالـ join آمن
    string deleteSql = ids.Count == 0
         ? "DELETE FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @TaskID;"
        : $"DELETE FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @TaskID AND Member_ID NOT IN ({string.Join(",", ids)});";

       using (var del = new SqlCommand(deleteSql, _conn, tx))
       {
          del.Parameters.AddWithValue("@TaskID", taskId);
          del.ExecuteNonQuery();
        }

      foreach (int memberId in ids)
      {
         using var ins = new SqlCommand(@"
             IF NOT EXISTS (SELECT 1 FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @TaskID AND Member_ID = @MemberID)
                  INSERT INTO [MEMBER_WORKS_ON_TASK] (Member_ID, Task_ID) VALUES (@MemberID, @TaskID);", _conn, tx);
         ins.Parameters.AddWithValue("@TaskID", taskId);
        ins.Parameters.AddWithValue("@MemberID", memberId);
        ins.ExecuteNonQuery();
    }
}

public bool TasksList_CreateTask(
    string title, string description, string deliverables, string priority,
    int dueDay, int dueMonth, int dueYear,
    int projectId, int subteamId, int leadMemberId, List<int> assignedMemberIds,
    int? timelineId = null)
{
   try
    {
        _conn.Open();
        using SqlTransaction tx = _conn.BeginTransaction();

        string query = @"
            DECLARE @NextTaskID INT;
            SELECT @NextTaskID = ISNULL(MAX(Task_ID), 0) + 1 FROM [TASK] WITH (UPDLOCK, HOLDLOCK);

            INSERT INTO [TASK] (
                Task_ID, Task_Title, Task_Description, Task_Deliverables,
                Task_Status, Task_Priority,
                T_Start_Date_Day, T_Start_Date_Month, T_Start_Date_Year,
                T_Due_Date_Day, T_Due_Date_Month, T_Due_Date_Year,
                Project_ID, Subteam_ID, Lead_Member_ID, Timeline_ID
            )
            VALUES (
                @NextTaskID, @Title, @Description, @Deliverables,
                'Pending', @Priority,
                DAY(GETDATE()), MONTH(GETDATE()), YEAR(GETDATE()),
                @DueDay, @DueMonth, @DueYear,
                @ProjectID, @SubteamID, @LeadMemberID, @TimelineID
            );

            SELECT @NextTaskID;";

        int newTaskId;
        using (var cmd = new SqlCommand(query, _conn, tx))
        {
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Deliverables", (object?)deliverables ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Priority", priority);
            cmd.Parameters.AddWithValue("@DueDay", dueDay);
            cmd.Parameters.AddWithValue("@DueMonth", dueMonth);
            cmd.Parameters.AddWithValue("@DueYear", dueYear);
            cmd.Parameters.AddWithValue("@ProjectID", projectId);
            cmd.Parameters.AddWithValue("@SubteamID", subteamId);
            cmd.Parameters.AddWithValue("@LeadMemberID", leadMemberId > 0 ? (object)leadMemberId : DBNull.Value);
            cmd.Parameters.AddWithValue("@TimelineID", (timelineId.HasValue && timelineId.Value > 0) ? (object)timelineId.Value : DBNull.Value);
            newTaskId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        SyncTaskAssignees(tx, newTaskId, assignedMemberIds);

        tx.Commit();
        return true;
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error (TasksList_CreateTask): " + ex.Message);
        return false;
    }
    finally
    {
        if (_conn.State == ConnectionState.Open) _conn.Close();
    }
}

public bool TasksList_UpdateTask(
    int taskId, string title, string description, string deliverables,
    string priority, string status, int dueDay, int dueMonth, int dueYear,
    List<int> assignedMemberIds, int? timelineId = null)
{
    try
    {
        _conn.Open();
        using SqlTransaction tx = _conn.BeginTransaction();

        string query = @"
            UPDATE [TASK]
            SET Task_Title        = @Title,
                Task_Description  = @Description,
                Task_Deliverables = @Deliverables,
                Task_Priority     = @Priority,
                Task_Status       = @Status,
                T_Due_Date_Day    = @DueDay,
                T_Due_Date_Month  = @DueMonth,
                T_Due_Date_Year   = @DueYear,
                Timeline_ID       = COALESCE(@TimelineID, Timeline_ID)
            WHERE Task_ID = @TaskID;";

        int rows;
        using (var cmd = new SqlCommand(query, _conn, tx))
        {
            cmd.Parameters.AddWithValue("@TaskID", taskId);
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Deliverables", (object?)deliverables ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Priority", priority);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@DueDay", dueDay);
            cmd.Parameters.AddWithValue("@DueMonth", dueMonth);
            cmd.Parameters.AddWithValue("@DueYear", dueYear);
            cmd.Parameters.AddWithValue("@TimelineID", (timelineId.HasValue && timelineId.Value > 0) ? (object)timelineId.Value : DBNull.Value);
            rows = cmd.ExecuteNonQuery();
        }

        if (rows == 0) return false;

        SyncTaskAssignees(tx, taskId, assignedMemberIds);

        tx.Commit();
        return true;
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error (TasksList_UpdateTask): " + ex.Message);
        return false;
    }
    finally
    {
        if (_conn.State == ConnectionState.Open) _conn.Close();
    }
}

public bool TasksList_DeleteTask(int taskId)
{
    try
    {
        _conn.Open();
        using SqlTransaction tx = _conn.BeginTransaction();

        string query = @"
            -- Save document IDs linked to this task before removing the link rows
            DECLARE @OrphanDocs TABLE (Document_ID INT);
            INSERT INTO @OrphanDocs (Document_ID)
            SELECT Document_ID FROM [TASK_DOCUMENT] WHERE Task_ID = @TaskID;

            DELETE FROM [MEMBER_WORKS_ON_TASK] WHERE Task_ID = @TaskID;
            DELETE FROM [TASK_DOCUMENT]        WHERE Task_ID = @TaskID;
            DELETE FROM [ASSISTANCE_REQUEST]   WHERE Task_ID = @TaskID;
            DELETE FROM [TASK]                 WHERE Task_ID = @TaskID;

            -- Delete feedback and documents that are no longer linked to any task or project
            DELETE FROM [FEEDBACK]
            WHERE Document_ID IN (
                SELECT Document_ID FROM @OrphanDocs
                WHERE Document_ID NOT IN (SELECT Document_ID FROM [TASK_DOCUMENT])
                  AND Document_ID NOT IN (SELECT Document_ID FROM [ATTACHED_TO])
            );

            DELETE FROM [DOCUMENT]
            WHERE Document_ID IN (
                SELECT Document_ID FROM @OrphanDocs
                WHERE Document_ID NOT IN (SELECT Document_ID FROM [TASK_DOCUMENT])
                  AND Document_ID NOT IN (SELECT Document_ID FROM [ATTACHED_TO])
            );";

        using (var cmd = new SqlCommand(query, _conn, tx))
        {
            cmd.Parameters.AddWithValue("@TaskID", taskId);
            cmd.ExecuteNonQuery();
        }

        tx.Commit();
        return true;
    }
    catch (SqlException ex)
    {
        Console.WriteLine("Database Error (TasksList_DeleteTask): " + ex.Message);
        return false;
    }
    finally
    {
        if (_conn.State == ConnectionState.Open) _conn.Close();
    }
}

        // Deletes a project and all its dependent records and relationships
        // within a single transaction to maintain database consistency.
        // Only the project itself and its task-related records are deleted;
        // shared documents and milestones are preserved.
        public bool DeleteProject(int projectId)
        {
            SqlTransaction? tx = null;

            try
            {
                _conn.Open();

                // Start a transaction to ensure all delete operations succeed together
                tx = _conn.BeginTransaction();

                string query = @"
                    -- Delete relationships connected to project tasks
                    DELETE FROM [MEMBER_WORKS_ON_TASK]
                    WHERE Task_ID IN (
                        SELECT Task_ID FROM [TASK]
                        WHERE Project_ID = @ProjectID
                    );

                    DELETE FROM [TASK_DOCUMENT]
                    WHERE Task_ID IN (
                        SELECT Task_ID FROM [TASK]
                        WHERE Project_ID = @ProjectID
                    );

                    DELETE FROM [ASSISTANCE_REQUEST]
                    WHERE Task_ID IN (
                        SELECT Task_ID FROM [TASK]
                        WHERE Project_ID = @ProjectID
                    );

                    -- Delete project tasks
                    DELETE FROM [TASK]
                    WHERE Project_ID = @ProjectID;

                    -- Delete project relationships
                    DELETE FROM [SUBTEAM_WORKS_ON_PROJECT]
                    WHERE Project_ID = @ProjectID;

                    DELETE FROM [ATTACHED_TO]
                    WHERE Project_ID = @ProjectID;

                    DELETE FROM [MILESTONE_PROJECT]
                    WHERE Project_ID = @ProjectID;

                    -- Delete the project itself
                    DELETE FROM [PROJECT]
                    WHERE Project_ID = @ProjectID;

                    SELECT @@ROWCOUNT;
                ";

                using SqlCommand cmd = new SqlCommand(query, _conn, tx);
                cmd.Parameters.AddWithValue("@ProjectID", projectId);

                // Check whether the project was actually deleted
                int rowsDeleted = Convert.ToInt32(cmd.ExecuteScalar());

                if (rowsDeleted == 0)
                {
                    tx.Rollback();
                    return false;
                }

                // Save all changes permanently
                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Undo all changes if any operation fails
                if (tx != null)
                {
                    try
                    {
                        tx.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        Console.WriteLine("Rollback Error: " + rollbackEx.Message);
                    }
                }

                Console.WriteLine("Database Error (DeleteProject): " + ex.Message);
                return false;
            }
            finally
            {
                // Dispose the transaction and close the connection
                if (tx != null)
                    tx.Dispose();

                if (_conn.State == ConnectionState.Open)
                    _conn.Close();
            }
        }
    }
}
