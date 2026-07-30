using System;
using Resunet.DAL.Models;
using Resunet.ViewModels;

namespace Resunet.ViewMapper
{
	public class PostMapper
	{
		public static PostModel MapPostViewModelToPostModel(PostViewModel model)
		{
			return new PostModel()
			{
				PostId = model.PostId,
				Title = model.Title ?? "",
				Intro = model.Intro ?? "",
				Status = model.Status
			};
		}

		public static PostViewModel MapPostModelToPostViewModel(PostModel model)
		{
			return new PostViewModel()
			{
                PostId = model.PostId,
                Title = model.Title,
                Intro = model.Intro,
                Status = model.Status,
				Created = model.Created,
            };
		}
	}
}

