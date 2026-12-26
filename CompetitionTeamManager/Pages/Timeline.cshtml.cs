using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CompetitionTeamManager.Models;

namespace CompetitionTeamManager.Pages
{
    public class TimelineModel : PageModel
    {

        //Database class from models folder
        private readonly DB_class DB;

        //Tables for the information this page uses
        public DataTable TimelineInfo { get; set; } = new DataTable();
        public DataTable Events { get; set; } = new DataTable();
        public DataTable Milestones { get; set; } = new DataTable();
        public DataTable Tasks { get; set; } = new DataTable();
        //Id of timeline being displayed
        public int TimelineId { get; set; }
        //Role of user seeing the timeline
        public string Role { get; set; } = "Guest";
        //ID of user seeing timeline
        public int UserId { get; set; } = 0;

        // Multi-week schedule state (Sunday-aligned)
        public DateTime WeekStart { get; set; }
        public int WeeksToShow { get; set; } = 2;
        public Dictionary<DateTime, List<DataRow>> EventsByDate { get; set; } = new Dictionary<DateTime, List<DataRow>>();
        public Dictionary<DateTime, List<DataRow>> TasksByDate { get; set; } = new Dictionary<DateTime, List<DataRow>>();

        //Constructor for database class
        public TimelineModel(DB_class db)
        {
            DB = db;
        }

        private static DateTime AlignToSunday(DateTime date)
        {
            return date.Date.AddDays(-(int)date.DayOfWeek);
        }

        //On getting of the page the following things should be executed
        //ID of the timeline being dispalyed is identified
        //Check the role of the USER
        //Check the ID of the USER
        //Retrieve the info about the timline, the timeline events, the timeline milestones, and linked tasks
        public IActionResult OnGet(int id = 1, string? weekStart = null, int weeks = 2)
        {
            TimelineId = id;
            WeeksToShow = weeks switch
            {
                1 => 1,
                4 => 4,
                _ => 2
            };

            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                Role = sessionRole;
            }
            else
            {
                Role = "Guest";
            }
            
            var sessionUserId = HttpContext.Session.GetInt32("UserID");
            if (sessionUserId.HasValue)
            {
                UserId = sessionUserId.Value;
            }

            TimelineInfo = DB.sqlCommand_getTimelineById(id);

            // Block Guests from viewing internal timelines
            if (Role == "Guest" && TimelineInfo.Rows.Count > 0)
            {
                bool isVisible = Convert.ToBoolean(TimelineInfo.Rows[0]["isVisible"]);
                if (!isVisible)
                {
                    return RedirectToPage("/Timelines");
                }
            }

            Events = DB.sqlCommand_getEventsForTimeline(id);
            Milestones = DB.sqlCommand_getMilestonesForTimeline(id);
            Tasks = DB.sqlCommand_getTasksForTimeline(id);

            // Group events and task deadlines by exact calendar date
            var allItemDates = new List<DateTime>();

            foreach (DataRow ev in Events.Rows)
            {
                if (ev["Event_Date_Year"] != DBNull.Value &&
                    ev["Event_Date_Month"] != DBNull.Value &&
                    ev["Event_Date_Day"] != DBNull.Value)
                {
                    int y = Convert.ToInt32(ev["Event_Date_Year"]);
                    int m = Convert.ToInt32(ev["Event_Date_Month"]);
                    int d = Convert.ToInt32(ev["Event_Date_Day"]);
                    try
                    {
                        DateTime dt = new DateTime(y, m, d);
                        if (!EventsByDate.ContainsKey(dt))
                            EventsByDate[dt] = new List<DataRow>();
                        EventsByDate[dt].Add(ev);
                        allItemDates.Add(dt);
                    }
                    catch { }
                }
            }

            foreach (DataRow t in Tasks.Rows)
            {
                if (t["T_Due_Date_Year"] != DBNull.Value &&
                    t["T_Due_Date_Month"] != DBNull.Value &&
                    t["T_Due_Date_Day"] != DBNull.Value)
                {
                    int y = Convert.ToInt32(t["T_Due_Date_Year"]);
                    int m = Convert.ToInt32(t["T_Due_Date_Month"]);
                    int d = Convert.ToInt32(t["T_Due_Date_Day"]);
                    try
                    {
                        DateTime dt = new DateTime(y, m, d);
                        if (!TasksByDate.ContainsKey(dt))
                            TasksByDate[dt] = new List<DataRow>();
                        TasksByDate[dt].Add(t);
                        allItemDates.Add(dt);
                    }
                    catch { }
                }
            }

            if (!string.IsNullOrWhiteSpace(weekStart) && DateTime.TryParse(weekStart, out DateTime parsedStart))
            {
                WeekStart = AlignToSunday(parsedStart);
            }
            else
            {
                DateTime today = DateTime.Today;
                var upcoming = allItemDates.Where(d => d >= today).OrderBy(d => d).ToList();
                if (upcoming.Count > 0)
                {
                    WeekStart = AlignToSunday(upcoming[0]);
                }
                else if (allItemDates.Count > 0)
                {
                    WeekStart = AlignToSunday(allItemDates.Min());
                }
                else
                {
                    WeekStart = AlignToSunday(today);
                }
            }

            return Page();
        }

        //When a Deleation of an event occurs
        public IActionResult OnPostDeleteEvent(int id, int eventId, string? weekStart = null, int weeks = 2)
        {
            //Check role type
            string currentRole = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                currentRole = sessionRole;
            }

            if (currentRole != "Admin" && currentRole != "Subteam Lead")
            {
                return RedirectToPage(new { id, weekStart, weeks });
            }

            DB.sqlCommand_deleteEvent(eventId);
            return RedirectToPage(new { id, weekStart, weeks });
        }
    }
}
