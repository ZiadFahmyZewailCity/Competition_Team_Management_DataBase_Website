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
            string connectionString = "Data Source=.; Initial Catalog=competition_team_manager; Integrated Security=True; TrustServerCertificate=True;";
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
                //Open the connection
                _conn.Open();
                
                //Create the SQL command & Attach it to your specific SQL connection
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
                //Close the connection regardless of if a exception occured or command was properly sent
                _conn.Close();
            }

            return DT_name;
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


    
    }
}