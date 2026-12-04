using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class DiscussionPageModel : PageModel
    {

        private readonly DB_class DB;

        // Tables for the information this page uses
        public DataTable PageInfo { get; set; } = new DataTable();
        public DataTable Messages { get; set; } = new DataTable();
        public DataTable GroupMembers { get; set; } = new DataTable();


        // Discussion page info and login user data
        public int PageId { get; set;}
        //Defaults to guest 
        public string Role { get ; set; } = "Guest";
        //Defaults to zero 
        public int UserId { get; set; } = 0; 


        //Properties the user updates/adds to the messgae 
        //So must be binded such that when user enters values into form 
        //Values reach the backend when OnPostAdd and OnPostEdit are called
        [BindProperty] public string MessageContent { get; set; } = "";
        [BindProperty] public int EditMessageId { get; set; }
        [BindProperty] public string EditedContent { get; set; } = "";

        public DiscussionPageModel(DB_class db)
        {
            DB = db;
        }


        //Check User Role
        //Check User Id  
        //Retrive Discussion Page, Messages, Discussion Page Members
        public IActionResult OnGet(int id = 1)
        {
            // ****** FOR TESTING ONLY REMOVE BEFORE MERGE
            string? testRole = Request.Query["role"];
            if (!string.IsNullOrEmpty(testRole))
            {
                HttpContext.Session.SetString("UserRole", testRole);
            }
            string? testUserId = Request.Query["userId"];
            if (int.TryParse(testUserId, out int parsedUserId))
            {
                HttpContext.Session.SetInt32("UserID", parsedUserId);
            }

            PageId = id;

            //Check User role (Defaults to guest)
            Role = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null )
            {
                Role = sessionRole;
            }

            //If guest redirect as guest should never have access to chats
            if (Role == "Guest")
            {
                return RedirectToPage("/Index");
            } 

            //Check UserId
            var sessionUserId = HttpContext.Session.GetInt32("UserID");
            if (sessionUserId.HasValue)
            {
                UserId = sessionUserId.Value;
            }

            PageInfo = DB.sqlCommand_getDiscussionPageById(PageId);
            //if no discussion page redirect back to discussion pages
            if (PageInfo.Rows.Count == 0)
            {
                return RedirectToPage("/DiscussionPages");
            }
            Messages = DB.sqlCommand_getMessagesForPage(PageId);
            GroupMembers = DB.sqlCommand_getGroupChatMembers(PageId);

            return Page(); 

        }
    

        //Check User Role
        //Check User ID
        //Check message valid (Not Empty)
        //Add message to database
        public IActionResult OnPostSendMessage(int id)
        {
            //Check User role (Defaults to guest)
            Role = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null )
            {
                Role = sessionRole;
            }

            //Redirect if guest
            if (Role == "Guest") 
            { 
                return RedirectToPage("/Index"); 
            }

            //Check User ID
            int currentUserId = HttpContext.Session.GetInt32("UserID") ?? 0;
            if (currentUserId <= 0)
            {
                TempData["ErrorMessage"] = "A valid signed-in UserID is required to post messages (for testing, pass ?role=Member&userId=1 in the URL).";
                return RedirectToPage(new { id });
            }

            //Check message not empty
            if (string.IsNullOrWhiteSpace(MessageContent))
            {
                return RedirectToPage(new { id });
            }

            DB.sqlCommand_postMessage(id, currentUserId, MessageContent.Trim());
            return RedirectToPage(new { id });
        }
    

        //Check user type
        //Check user is author or admin
        //Update message
        public IActionResult OnPostEditMessage(int id)
        {

            //Check User role (Defaults to guest)
            Role = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null )
            {
                Role = sessionRole;
            }

            //Guest or edit empty then redirect
            if (Role == "Guest" || string.IsNullOrWhiteSpace(EditedContent))
            {
                return RedirectToPage(new { id });
            }

            //Get user ID, 0 if null
            int currentUserId = HttpContext.Session.GetInt32("UserID") ?? 0;

            DataTable pageMessages = DB.sqlCommand_getMessagesForPage(id);
            //We find the message with the matching msg_ID, will return null if no matching message is found 
            DataRow? targetMsg = pageMessages.AsEnumerable()
                .FirstOrDefault(r => Convert.ToInt32(r["msg_ID"]) == EditMessageId);

            //If no matching message is found
            if (targetMsg == null)
            {
                return RedirectToPage(new { id });
            }

            //Either belongs to user or is admin
            int authorId = Convert.ToInt32(targetMsg["User_ID"]);
            if (Role != "Admin" && (currentUserId <= 0 || authorId != currentUserId))
            {
                TempData["ErrorMessage"] = "You can only edit your own messages.";
                return RedirectToPage(new { id });
            }
           
            //Edit is null
            DB.sqlCommand_updateMessage(EditMessageId, EditedContent.Trim());
            return RedirectToPage(new { id });


        }


        //Check user type
        //Check user is author or admin
        //Delete message
        public IActionResult OnPostDeleteMessage(int id, int msgId)
        {
            //Check User role (Defaults to guest)
            Role = "Guest";
            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (sessionRole != null )
            {
                Role = sessionRole;
            }

            //Guest or edit empty then redirect
            if (Role == "Guest")
            {
                return RedirectToPage("/Index");
            }

            //Get user ID, 0 if null
            int currentUserId = HttpContext.Session.GetInt32("UserID") ?? 0;

            DataTable pageMessages = DB.sqlCommand_getMessagesForPage(id);
            //We find the message with the matching msg_ID, will return null if no matching message is found 
            DataRow? targetMsg = pageMessages.AsEnumerable()
                .FirstOrDefault(r => Convert.ToInt32(r["msg_ID"]) == msgId);

            //If no matching message is found
            if (targetMsg == null)
            {
                return RedirectToPage(new { id });
            }

            //Either belongs to user or is admin
            int authorId = Convert.ToInt32(targetMsg["User_ID"]);
            if (Role != "Admin" && (currentUserId <= 0 || authorId != currentUserId))
            {
                TempData["ErrorMessage"] = "You can only edit your own messages.";
                return RedirectToPage(new { id });
            }
           
            //Edit is null
            DB.sqlCommand_deleteMessage(msgId);
            return RedirectToPage(new { id });
        }


    }



}
