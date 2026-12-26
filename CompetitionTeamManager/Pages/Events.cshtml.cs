using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class EventsModel : PageModel
    {
        private readonly DB_class DB;
        public DataTable AllEvents { get; set; } = new DataTable();
        public List<DataRow> Upcoming { get; set; } = new List<DataRow>();
        public Dictionary<DateTime, List<DataRow>> EventsByDate { get; set; } = new Dictionary<DateTime, List<DataRow>>();
        public DateTime WeekStart { get; set; }
        public int WeeksToShow { get; set; } = 2;

        public EventsModel(DB_class db)
        {
            DB = db;
        }

        private static DateTime AlignToMonday(DateTime date)
        {
            int diff = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-diff);
        }

        public void OnGet(string? weekStart = null, int weeks = 2)
        {
            WeeksToShow = weeks switch
            {
                1 => 1,
                4 => 4,
                _ => 2
            };

            string role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            AllEvents = DB.GetEvents(role == "Guest");

            DateTime today = DateTime.Today;
            if (!string.IsNullOrWhiteSpace(weekStart) &&
                DateTime.TryParseExact(weekStart, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedStart))
            {
                WeekStart = AlignToMonday(parsedStart);
            }
            else
            {
                WeekStart = AlignToMonday(today);
            }

            // Group events by exact calendar date and collect upcoming events from today onwards
            foreach (DataRow row in AllEvents.Rows)
            {
                if (row["Event_Date"] == DBNull.Value)
                    continue;

                DateTime evDate = ((DateTime)row["Event_Date"]).Date;
                if (!EventsByDate.ContainsKey(evDate))
                    EventsByDate[evDate] = new List<DataRow>();
                EventsByDate[evDate].Add(row);

                if (evDate >= today)
                    Upcoming.Add(row);
            }
        }
    }
}