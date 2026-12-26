using System.Data;
using CompetitionTeamManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompetitionTeamManager.Pages
{
    public class ContactUsModel : PageModel
    {
        private DB_class DB;

        public DataTable TeamInfo { get; set; } = new DataTable();

        public ContactUsModel(DB_class db)
        {
            DB = db;
        }

        public void OnGet()
        {
            TeamInfo = DB.Welcome_GetTeamInfo();
        }
    }
}