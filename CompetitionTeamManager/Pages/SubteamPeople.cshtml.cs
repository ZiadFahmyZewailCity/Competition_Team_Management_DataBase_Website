using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace CompetitionTeamManager.Pages
{
	public class SubteamPeopleModel : PageModel
	{
		public class Member
		{
			public int UserID { get; set; }
			public string Name { get; set; }
			public string Email { get; set; }
			public string Major { get; set; }
			public bool IsActive { get; set; }
		}

		public List<Member> Members { get; set; }

		public void OnGet()
		{
			Members = new List<Member>
			{
				new Member
				{
					UserID = 101,
					Name = "Ahmed Ali",
					Email = "ahmed@gmail.com",
					Major = "CIE",
					IsActive = true
				},

				new Member
				{
					UserID = 102,
					Name = "Sara Mohamed",
					Email = "sara@gmail.com",
					Major = "Renewable",
					IsActive = true
				},

				new Member
				{
					UserID = 103,
					Name = "Omar Hassan",
					Email = "omar@gmail.com",
					Major = "CIE",
					IsActive = false
				},

				new Member
				{
					UserID = 104,
					Name = "Mariam Adel",
					Email = "mariam@gmail.com",
					Major = "ME",
					IsActive = true
				}
			};
		}
	}
}