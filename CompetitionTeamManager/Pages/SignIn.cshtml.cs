using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace CompetitionTeamManager.Pages
{
    public class SignInModel : PageModel
    {
        private readonly DB_class _db;

        public SignInModel(DB_class db)
        {
            _db = db;
        }

        [BindProperty] public string Username { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public void OnGet() { }

        public IActionResult OnPost()
        {
            DataTable dt = _db.SignIn_CheckLogin(Username, Password);

            if (dt.Rows.Count == 0)
            {
                ErrorMessage = "Wrong username or password.";
                return Page();
            }

            DataRow row = dt.Rows[0];
            HttpContext.Session.SetInt32("UserID", (int)row["UserID"]);
            HttpContext.Session.SetString("UserRole", row["UserRole"].ToString()!);
            HttpContext.Session.SetString("FirstName", row["First_Name"].ToString()!);

            return RedirectToPage("/Index");
        }
    }
}