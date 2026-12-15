using System.ComponentModel;
using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class TimelinesModel : PageModel
    {

        private readonly DB_class DB;

        //Tables for the information this page uses
        public DataTable Timelines { get; set; } = new DataTable(); 
        public string Role { get; set; } = "Guest";
        public int UserID { get; set; } = 0;

        //Properties the USER adds when adding a new event to timeline
        //So must be binded such that when user enters values into form 
        //Values reach the backend when OnPostAdd and OnPostEdit are called
        [BindProperty] public string SelectedType { get; set; } = "Timeline";
        [BindProperty] public int TargetTimelineId { get; set; }
        [BindProperty] public string Title { get; set; } = "";
        [BindProperty] public string Description { get; set; } = "";
        [BindProperty] public DateTime EventDate { get; set; } = DateTime.Today;
        [BindProperty] public bool IsVisible { get; set; } = true;

        //Constructor for database class
        public TimelinesModel(DB_class db)
        {
            DB = db;
        }


        //On getting of the page the following things should be executed
        //Check of the USER role
        //Check of the USER ID
        //Gets the timelines
        public void OnGet()
        {
            string? testRole = Request.Query["role"];
            if (!string.IsNullOrEmpty(testRole))
            {
                HttpContext.Session.SetString("UserRole", testRole);
            }
            
            //Check User Role
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if(sessionRole != null)
            {
                Role = sessionRole;
            }
            else
            {
                Role = "Guest";
            }

            //Check user ID 
            var sessionUserId = HttpContext.Session.GetInt32("UserID");
            if (sessionUserId.HasValue)
            {
                UserID = sessionUserId.Value;
            }

            //Return the timelines based on role
            Timelines = DB.sqlCommand_getTimelines(Role == "Guest");
        }

        //Meant for when a subteamLead or Admin add a timeline or event
        //Check USER role
        //Check Type Selected (Event or Timeline) 
        //Checks the type of user adding the type Selected
        public IActionResult OnPostAdd()
        {
            //Checking role (Defaults to Guest)
            string currentRole = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                currentRole = sessionRole;
            }
            //If not either then displays error message
            if (currentRole != "Admin" && currentRole != "Subteam Lead")
            {
                TempData["ErrorMessage"] = "Only Admins and Subteam Leads can add timelines or events (Current role: " + currentRole + ").";
                return RedirectToPage();
            }

            //Empty title error
            if (string.IsNullOrWhiteSpace(Title))
            {
                TempData["ErrorMessage"] = "Title cannot be empty.";
                return RedirectToPage();
            }
            
            //Check User Id
            int currentUserId = 0;
            var sessionUserId = HttpContext.Session.GetInt32("UserID");
            if (sessionUserId.HasValue)
            {
                currentUserId = sessionUserId.Value;
            }

            //If type is event
            if (SelectedType == "Event")
            {
                //If not timelines exist this catches this edge case
                if (TargetTimelineId <= 0)
                {
                    TempData["ErrorMessage"] = "Create a Timeline first before adding an Event.";
                    return RedirectToPage();
                }

                //This check is so we can track if its was a subTeam Lead or an admin who created the event
                if (currentRole == "Admin" && currentUserId > 0)
                {
                    DB.sqlCommand_addEventToTimeline(TargetTimelineId, Title, Description, EventDate.Day, EventDate.Month, EventDate.Year, null, currentUserId);
                }
                else if (currentUserId > 0)
                {
                    DB.sqlCommand_addEventToTimeline(TargetTimelineId, Title, Description, EventDate.Day, EventDate.Month, EventDate.Year, currentUserId, null);
                }
                else
                {
                    DB.sqlCommand_addEventToTimeline(TargetTimelineId, Title, Description, EventDate.Day, EventDate.Month, EventDate.Year, null, null);
                }
            }
            else
            {
                //This check is so we can track if its was a SubTeam Lead or an admin who created the Timeline
                if (currentRole == "Admin" && currentUserId > 0)
                {
                    DB.sqlCommand_addTimeline(Title, Description, IsVisible, null, currentUserId);
                }
                else if (currentUserId > 0)
                {
                    DB.sqlCommand_addTimeline(Title, Description, IsVisible, currentUserId, null);
                }
                else
                {
                    DB.sqlCommand_addTimeline(Title, Description, IsVisible, null, null);
                }
            }

            return RedirectToPage();
        }

        //Meant for when SubTeamLead or Admin Edits a timeline
        //Check USER Role
        //Perform the Update
        public IActionResult OnPostEdit()
        {
            string currentRole = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                currentRole = sessionRole;
            }
            

            // Only Admins and Subteam Leads are allowed to edit timelines
            if (currentRole != "Admin" && currentRole != "Subteam Lead")
            {
                TempData["ErrorMessage"] = "Only Admins and Subteam Leads can edit timelines.";
                return RedirectToPage();
            }

            if (string.IsNullOrWhiteSpace(Title))
            {
                TempData["ErrorMessage"] = "Title cannot be empty.";
                return RedirectToPage();
            }


            DB.sqlCommand_updateTimeline(TargetTimelineId, Title, Description, IsVisible);
            return RedirectToPage();
            }

        //Meant for when SubTeamLead or Admin deletes a timeline
        //Check USER Role
        //Perform the Update
        public IActionResult OnPostDelete(int id)
        {
            string currentRole = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null)
            {
                currentRole = sessionRole;
            }

            // Only Admins and Subteam Leads are allowed to delete timelines
            if (currentRole != "Admin" && currentRole != "Subteam Lead")
            {
                TempData["ErrorMessage"] = "Only Admins and Subteam Leads can delete timelines.";
                return RedirectToPage();
            }

            DB.sqlCommand_deleteTimeline(id);
            return RedirectToPage();
        }
    }
}
