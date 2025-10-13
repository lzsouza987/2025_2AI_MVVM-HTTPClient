
using Aula_MVVM_HTTPClient.ViewModels;

namespace Aula_MVVM_HTTPClient.Views;

public partial class PostView : ContentPage
{
	PostViewModel viewModel;
	
	public PostView()
	{
		InitializeComponent();	
		viewModel = new PostViewModel();
		BindingContext = viewModel;
	
	}
}