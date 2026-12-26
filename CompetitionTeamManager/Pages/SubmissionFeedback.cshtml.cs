using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class SubmissionFeedbackModel : PageModel
    {
        private DB_class DB;
        public DataTable Submissions { get; set; } = new DataTable();

        public SubmissionFeedbackModel(DB_class db)
        {
            DB = db;
        }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserRole") != "Subteam Lead")
                return RedirectToPage("/SignIn");

            int leadId = HttpContext.Session.GetInt32("UserID") ?? 0;
            Submissions = DB.Feedback_GetSubmissions(leadId);
            return Page();
        }

        public IActionResult OnPost(int documentId, string comment, int rating)
        {
            if (HttpContext.Session.GetString("UserRole") != "Subteam Lead")
                return RedirectToPage("/SignIn");

            int leadId = HttpContext.Session.GetInt32("UserID") ?? 0;
            if (rating >= 1 && rating <= 5)
                DB.Feedback_Add(documentId, leadId, comment, rating);

            return RedirectToPage();
        }
    }
}