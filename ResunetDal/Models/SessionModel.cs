using System;
using System.ComponentModel.DataAnnotations;

namespace Resunet.DAL.Models
{
	public class SessionModel
	{
        [Key]
        public Guid DbSessionId { get; set; }
        public string? SessionData { get; set; }
	    public DateTime Created { get; set; }
        public DateTime LastAccess { get; set; }
        public int? UserId { get; set; }
    }
}