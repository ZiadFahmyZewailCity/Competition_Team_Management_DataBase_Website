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

        //Id of timeline being displayed
        public int TimelineId { get; set; }
        //Role of user seeing the timeline
        public string Role { get; set; } = "Guest";
        //ID of user seeing timeline
        public int UserId { get; set; } = 0;

        //Constructor for database class
        public TimelineModel(DB_class db)
        {
            DB = db;
        }

        //On getting of the page the following things should be executed
        //ID of the timeline being dispalyed is identified
        //Check the role of the USER
        //Check the ID of the USER
        //Retrieve the info about the timline, the timeline events, the timeline milestones
        public IActionResult OnGet(int id = 1)
        {
            //****** FOR TESTING ONLY REMOVE BEFORE MERGE
            string? testRole = Request.Query["role"];
            if (!string.IsNullOrEmpty(testRole))
            {
                HttpContext.Session.SetString("UserRole", testRole);
            }

            TimelineId = id;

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

            return Page();
        }

        //When a Deleation of an event occurs
        public IActionResult OnPostDeleteEvent(int id, int eventId)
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
                return RedirectToPage(new { id });
            }

            DB.sqlCommand_deleteEvent(eventId);
            return RedirectToPage(new { id });
        }
    }
}
