using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class GalleryModel : PageModel
    {
        private DB_class DB;
        public DataTable Photos { get; set; } = new DataTable();

        public GalleryModel(DB_class db)
        {
            DB = db;
        }

        public void OnGet()
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            Photos = DB.GetGalleryPhotos(role == "Guest");
        }
    }
}