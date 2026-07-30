using System;
using System.ComponentModel.DataAnnotations;

namespace Resunet.DAL.Models
{
	public class ProfileModel
	{
		[Key]
		public int? ProfileId { get; set; }
	    public int UserId { get; set; }
        public string? ProfileName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ProfileImage { get; set; }
		public ProfileStatusEnum ProfileStatus { get; set; }
	}
}

