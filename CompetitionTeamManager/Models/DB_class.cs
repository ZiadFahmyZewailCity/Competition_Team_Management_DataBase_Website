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
                "Data Source=.; Initial Catalog=competition_team_manager; Integrated Security=True; TrustServerCertificate=True;";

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

        public bool AddProject(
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

        public bool UpdateProject(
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
                    (
                        SELECT STRING_AGG(CONCAT(U.First_Name, ' ', U.Last_Name), ', ')
                        FROM [LEADS_SUBTEAM] L
                        JOIN [User] U
                            ON U.UserID = L.Member_ID
                        WHERE L.Subteam_ID = S.Subteam_ID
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
            string query = @"
                DECLARE @NextEventID INT = (SELECT ISNULL(MAX(Event_ID), 0) + 1 FROM [EVENT]);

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

                INSERT INTO [TIMELINE_EVENT] (timeLine_ID, Event_ID)
                VALUES (@TimelineID, @NextEventID);
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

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
        // SQL Insert Query
        // Adds a new timeline to [TIMELINE]
        // Uses Query 7.4 (Adjusted)
        */
        public void sqlCommand_addTimeline(
            string title,
            string? description,
            bool isVisible,
            int? memberId,
            int? adminId)
        {
            string query = @"
                INSERT INTO [TIMELINE] (timeLine_ID, title, DESCRIPTION_, isVisible, member_ID, Admin_ID)
                VALUES (
                    (SELECT ISNULL(MAX(timeLine_ID), 0) + 1 FROM [TIMELINE]),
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

                // Create the SQL command & attach it to your specific SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach all parameter values
                sql_cmd.Parameters.AddWithValue("@Title", title);
                sql_cmd.Parameters.AddWithValue("@Description", (object?)description ?? DBNull.Value);
                sql_cmd.Parameters.AddWithValue("@IsVisible", isVisible ? 1 : 0);
                sql_cmd.Parameters.AddWithValue("@MemberID", (object?)memberId ?? DBNull.Value);
                sql_cmd.Parameters.AddWithValue("@AdminID", (object?)adminId ?? DBNull.Value);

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
        // Unlinks junction rows and deletes a timeline by ID
        // Uses Query 7.6 (Adjusted)
        */
        public void sqlCommand_deleteTimeline(int timelineId)
        {
            string query = @"
                DELETE FROM [TIMELINE_EVENT]     WHERE timeLine_ID = @TimelineID;
                DELETE FROM [TIMELINE_MILESTONE] WHERE timeLine_ID = @TimelineID;
                DELETE FROM [TIMELINE]           WHERE timeLine_ID = @TimelineID;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your specific SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@TimelineID", timelineId);

                // Execute the DELETE commands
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

                // Create the SQL command & attach it to your specific SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@EventID", eventId);

                // Execute the DELETE commands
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
                DELETE FROM [BELONGS_TO]
                WHERE Subteam_ID = @Subteam_ID
                  AND Member_ID = @Member_ID;";

            try
            {
                _conn.Open();

                using SqlCommand sql_cmd = new SqlCommand(query, _conn);
                sql_cmd.Parameters.AddWithValue("@Subteam_ID", subteamID);
                sql_cmd.Parameters.AddWithValue("@Member_ID", memberID);

                int rowsAffected = sql_cmd.ExecuteNonQuery();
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
        // SQL Retrieval Query
        // Returns all subteams for the Create New Discussion multi-select list
        // Uses Query 4.1 (Adjusted)
        */
        public DataTable sqlCommand_getAllSubteams()
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT Subteam_ID, Subteam_Name
                FROM [SUBTEAM]
                ORDER BY Subteam_Name ASC;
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
        public void sqlCommand_createDiscussionPage(
            string title,
            string topic,
            int? userId,
            List<int> subteamIds)
        {
            string insertPageQuery = @"
                DECLARE @NextPageID INT = (SELECT ISNULL(MAX(page_ID), 0) + 1 FROM [DISCUSSION_PAGE]);

                INSERT INTO [DISCUSSION_PAGE] (page_ID, title, topic, creation_date, User_ID)
                VALUES (@NextPageID, @Title, @Topic, GETDATE(), @UserID);

                SELECT @NextPageID;
            ";

            string linkSubteamQuery = @"
                INSERT INTO [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] (Subteam_ID, page_ID)
                VALUES (@SubteamID, @PageID);
            ";

            try
            {
                // Open the connection
                _conn.Open();

                int createdPageId = 1;

                // Create the SQL command & attach it to your SQL connection
                using (SqlCommand sql_cmd = new SqlCommand(insertPageQuery, _conn))
                {
                    // Attach parameter values
                    sql_cmd.Parameters.AddWithValue("@Title", title);
                    sql_cmd.Parameters.AddWithValue("@Topic", topic);
                    sql_cmd.Parameters.AddWithValue("@UserID", (object?)userId ?? DBNull.Value);

                    // Execute the INSERT and retrieve the generated page_ID
                    createdPageId = Convert.ToInt32(sql_cmd.ExecuteScalar());
                }

                // Link each selected subteam to the new discussion page
                if (subteamIds != null)
                {
                    foreach (int subteamId in subteamIds.Distinct())
                    {
                        using SqlCommand link_cmd = new SqlCommand(linkSubteamQuery, _conn);
                        link_cmd.Parameters.AddWithValue("@SubteamID", subteamId);
                        link_cmd.Parameters.AddWithValue("@PageID", createdPageId);
                        link_cmd.ExecuteNonQuery();
                    }
                }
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
        // Updates an existing discussion page's title and topic
        // Uses Query 9.3 (Adjusted)
        */
        public void sqlCommand_updateDiscussionPage(
            int pageId,
            string title,
            string topic)
        {
            string query = @"
                UPDATE [DISCUSSION_PAGE]
                SET title = @Title,
                    topic = @Topic
                WHERE page_ID = @PageID;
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
        // Deletes messages, unlinks subteams, and deletes a discussion page by ID
        // Uses Query 9.6 (Adjusted)
        */
        public void sqlCommand_deleteDiscussionPage(int pageId)
        {
            string query = @"
                DELETE FROM [MESSAGE]                             WHERE Page_ID = @PageID;
                DELETE FROM [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] WHERE page_ID = @PageID;
                DELETE FROM [DISCUSSION_PAGE]                     WHERE page_ID = @PageID;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@PageID", pageId);

                // Execute the DELETE commands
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
                DECLARE @NextMsgID INT = (SELECT ISNULL(MAX(msg_ID), 0) + 1 FROM [MESSAGE]);

                INSERT INTO [MESSAGE] (msg_ID, Content, post_date, User_ID, Page_ID)
                VALUES (@NextMsgID, @Content, GETDATE(), @UserID, @PageID);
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
            string content)
        {
            string query = @"
                UPDATE [MESSAGE]
                SET Content = @Content
                WHERE msg_ID = @MsgID;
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
        // Deletes a message from [MESSAGE] by ID
        // Uses Query 9.5 (Adjusted)
        */
        public void sqlCommand_deleteMessage(int msgId)
        {
            string query = @"
                DELETE FROM [MESSAGE]
                WHERE msg_ID = @MsgID;
            ";

            try
            {
                // Open the connection
                _conn.Open();

                // Create the SQL command & attach it to your SQL connection
                using SqlCommand sql_cmd = new SqlCommand(query, _conn);

                // Attach parameter value
                sql_cmd.Parameters.AddWithValue("@MsgID", msgId);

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
                _conn.Close();
            }
        }



        /*
        // SQL Retrieval Query
        // Returns active members and leads belonging to the subteam(s) associated with a discussion page
        // Uses Query 3.2 (Adjusted)
        */
        public DataTable sqlCommand_getGroupChatMembers(int pageId)
        {
            DataTable DT_name = new DataTable();
            string query = @"
                SELECT DISTINCT
                    U.UserID,
                    U.First_Name + ' ' + U.Last_Name AS FullName,
                    CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM [LEADS_SUBTEAM] LS
                            JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] S2 ON LS.Subteam_ID = S2.Subteam_ID
                            WHERE LS.Member_ID = U.UserID AND S2.page_ID = @PageID
                        ) THEN 'Subteam Lead'
                        ELSE 'Member'
                    END AS MemberRole
                FROM [User] U
                WHERE U.IsActive = 1
                  AND (
                      U.UserID IN (
                          SELECT B.Member_ID
                          FROM [BELONGS_TO] B
                          JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP ON B.Subteam_ID = SADP.Subteam_ID
                          WHERE SADP.page_ID = @PageID
                      )
                      OR U.UserID IN (
                          SELECT LS.Member_ID
                          FROM [LEADS_SUBTEAM] LS
                          JOIN [SUBTEAM_ASSOCIATED_TO_DISCUSSION_PAGE] SADP ON LS.Subteam_ID = SADP.Subteam_ID
                          WHERE SADP.page_ID = @PageID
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