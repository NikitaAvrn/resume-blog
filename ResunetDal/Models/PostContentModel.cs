using System;
using System.ComponentModel.DataAnnotations;

namespace Resunet.DAL.Models
{
	public class PostContentModel
	{
		[Key]
		public int? PostContentId { get; set; }
		public int? PostId { get; set; }
		public int ContentItemType { get; set; }
		public string Value { get; set; } = "";
	}
}