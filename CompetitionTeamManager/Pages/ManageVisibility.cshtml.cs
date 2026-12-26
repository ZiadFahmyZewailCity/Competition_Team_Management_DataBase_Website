using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class ManageVisibilityModel : PageModel
    {
        private DB_class DB;
        public DataTable Items { get; set; } = new DataTable();

        public ManageVisibilityModel(DB_class db)
        {
            DB = db;
        }

        private bool IsAdmin => HttpContext.Session.GetString("UserRole") == "Admin";

        public IActionResult OnGet()
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");
            Items = DB.Visibility_GetAll();
            return Page();
        }

        public IActionResult OnPost(string itemType, int itemId, bool isVisible)
        {
            if (!IsAdmin) return RedirectToPage("/SignIn");
            DB.Visibility_Set(itemType, itemId, isVisible);
            return RedirectToPage();
        }
    }
}