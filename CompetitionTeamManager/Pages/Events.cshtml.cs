using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class EventsModel : PageModel
    {
        private DB_class DB;
        public DataTable AllEvents { get; set; } = new DataTable();
        public List<DataRow> Upcoming { get; set; } = new List<DataRow>();
        public DateTime WeekStart { get; set; }

        public EventsModel(DB_class db)
        {
            DB = db;
        }

        public void OnGet()
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            AllEvents = DB.GetEvents(role == "Guest");

            // Monday of the current week
            DateTime today = DateTime.Today;
            int diff = ((int)today.DayOfWeek + 6) % 7;
            WeekStart = today.AddDays(-diff);

            // events from today onwards
            foreach (DataRow row in AllEvents.Rows)
            {
                if (row["Event_Date"] != DBNull.Value && (DateTime)row["Event_Date"] >= today)
                    Upcoming.Add(row);
            }
        }
    }
}