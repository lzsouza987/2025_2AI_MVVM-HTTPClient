

using Aula_MVVM_HTTPClient.Models;

namespace Aula_MVVM_HTTPClient.Views;

public partial class PostView : ContentPage
{
	public PostView()
	{
		InitializeComponent();

		var post = new Post
		{
			Id = 1,
			UserId = 1,
			Title = "Test",
			Body = "Test",
		};
		BindingContext = post;
	}
}