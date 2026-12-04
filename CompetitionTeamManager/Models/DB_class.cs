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


    }
}