using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class ManageUsersModel : PageModel
    {
        private DB_class DB;
        public DataTable Users { get; set; } = new DataTable();

        [TempData]
        public string? Message { get; set; }

        public ManageUsersModel(DB_class db)
        {
            DB = db;
        }

        private bool IsAdmin => HttpContext.Session.GetString("UserRole") == "Admin";

        public IActionResult OnGet()
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");
            Users = DB.Users_GetAll();
            return Page();
        }

        public IActionResult OnPostCreate(string username, string firstName, string lastName,
                                          string password, string email, bool isAdmin)
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");

            bool ok = DB.Users_Create(username, firstName, lastName, password, email, isAdmin);
            Message = ok ? "User created." : "Could not create the user. The username or email may already exist.";
            return RedirectToPage();
        }

        public IActionResult OnPostSetActive(int userId, bool isActive)
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");

            // An admin can't deactivate their own account
            if (userId != HttpContext.Session.GetInt32("UserID"))
                DB.Users_SetActive(userId, isActive);

            return RedirectToPage();
        }
    }
}