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


        // Stores error messages to display when login fails
        public string ErrorMessage { get; set; } = "";

        public void OnGet() { }

        public IActionResult OnPost()
        {

            // stops earlu if the username or password is empty
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter both username and password.";
                return Page();
            }

            DataTable dt = _db.SignIn_CheckLogin(Username, Password);

            if (dt.Rows.Count == 0)
            {
                ErrorMessage = "Wrong username or password.";
                return Page();
            }

            DataRow row = dt.Rows[0];

            //Store the user's ID in the session
            HttpContext.Session.SetInt32("UserID", (int)row["UserID"]);

            //Strores the user's role 
            HttpContext.Session.SetString("UserRole", row["UserRole"].ToString()!);

            //Strores the user's first name 
            HttpContext.Session.SetString("FirstName", row["First_Name"].ToString()!);

            //redirects to homepage if successful login
            return RedirectToPage("/Index");
        }
    }
}