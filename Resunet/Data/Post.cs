using System;
using Resunet.DAL;
using Resunet.DAL.Models;

namespace Resunet.BL.Data
{
	public class Post: IPost
	{
        private readonly IPostDAL postDAL;

		public Post(IPostDAL postDAL)
		{
            this.postDAL = postDAL;
		}

        public async Task<int?> AddOrUpdate(PostModel model)
        {
            model.Modified = DateTime.Now;
            if(model.PostId == null)
            {
                model.Created = model.Modified;
                model.PostId = await this.postDAL.Create(model);
            }
            else
            {
                await this.postDAL.Update(model);
            }
            return model.PostId;
        }

        public async Task AddOrUpdateContentItems(IEnumerable<PostContentModel> items)
        {
            foreach(PostContentModel model in items)
            {
                if(model.PostContentId == null)
                {
                    model.PostContentId = await this.postDAL.CreateContent(model);
                }
                else
                {
                    await this.postDAL.UpdateContent(model);
                }
            }
        }

        public async Task<PostModel> Get(int postId)
        {
            return await this.postDAL.Get(postId);
        }

        public async Task<List<PostContentModel>> GetPostItems(int postId)
        {
            var result = await this.postDAL.GetContent(postId);
            return result.ToList();
        }
    }
}

