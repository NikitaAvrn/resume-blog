using Resunet.DAL.Models;

namespace Resunet.DAL
{
	public interface IPostDAL
	{
		Task<int?> Create(PostModel model);

		Task<PostModel> Get(int postId);

        Task<int?> Update(PostModel model);

		Task Delete(int postId);

        Task<int?> CreateContent(PostContentModel model);

        Task<IEnumerable<PostContentModel>> GetContent(int postId);

        Task<int?> UpdateContent(PostContentModel model);

        Task DeleteContent(int postContentId);

        //Task DeleteContentByPostId(int postContentId);
    }
}