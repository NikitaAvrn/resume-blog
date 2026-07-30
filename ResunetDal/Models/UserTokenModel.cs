using System;
using System.ComponentModel.DataAnnotations;

namespace Resunet.DAL.Models
{
	public class UserTokenModel
	{
        [Key]
        public string UserTokenId { get; set; } = null!;
        public int? UserId { get; set; }
        public DateTime Created { get; set; }
    }
}

