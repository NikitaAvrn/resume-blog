using System;
using Resunet.DAL.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Resunet.DAL
{
	public class PostDAL: IPostDAL
	{
        public async Task<int?> Create(PostModel model)
        {
            string sql = @"
                INSERT INTO Post (UserId, UniqueId, Title, Intro, Created, Modified, Status)
                VALUES (@UserId, @UniqueId, @Title, @Intro, @Created, @Modified, @Status) RETURNING PostId;";
            return await DbHelper.ExecuteAsync(sql, model);
        }

        public async Task<int?> CreateContent(PostContentModel model)
        {
            string sql = @"
                    INSERT INTO PostContent (PostId, ContentItemType, Value)
                    VALUES (@PostId, @ContentItemType, @Value) RETURNING PostContentId;";
            return await DbHelper.ExecuteAsync(sql, model);
        }

        public async Task Delete(int postId)
        {
            string sql = "DELETE FROM Post WHERE PostId = @postId";
            await DbHelper.ExecuteAsync(sql, new { postId = postId});
        }

        public async Task DeleteContent(int postContentId)
        {
            string sql = "DELETE FROM PostContent WHERE PostContentId = @postContentId";
            await DbHelper.ExecuteAsync(sql, new { postContentId = postContentId });
        }

        public async Task<PostModel> Get(int postId)
        {
            string sql = @"
                SELECT PostId, UserId, UniqueId, Title, Intro, Created, Modified, Status
                FROM Post
                WHERE PostId = @postId";
            return await DbHelper.QuerySingleAsync<PostModel>(sql, new { postId = postId }) ?? new PostModel();
        }

        public async Task<IEnumerable<PostContentModel>> GetContent(int postId)
        {
            string sql = @"
                SELECT PostContentId, PostId, ContentItemType, Value
                FROM PostContent
                WHERE PostId = @postId";
            return await DbHelper.QueryAsync<PostContentModel>(sql, new { postId = postId });
        }

        public async Task<int?> Update(PostModel model)
        {
            string sql = @"
                UPDATE Post
                SET UserId = @UserId,
                    UniqueId = @UniqueId,
                    Title = @Title,
                    Intro = @Intro,
                    Created = @Created,
                    Modified = @Modified,
                    Status = @Status
                WHERE PostId = @PostId";
            return await DbHelper.ExecuteAsync(sql, model);
        }

        public async Task<int?> UpdateContent(PostContentModel model)
        {
            string sql = @"
                UPDATE PostContent
                SET ContentItemType = @ContentItemType,
                    Value = @Value
                WHERE PostId = @PostContentId";
            return await DbHelper.ExecuteAsync(sql, model);
        }
    }
}

