using System;
using Resunet.DAL.Models;

namespace Resunet.BL.Data
{
	public interface IPost
	{
		Task<PostModel> Get(int postId);

		Task<int?> AddOrUpdate(PostModel model);

		Task<List<PostContentModel>> GetPostItems(int postId);

		Task AddOrUpdateContentItems(IEnumerable<PostContentModel> items);
	}
}