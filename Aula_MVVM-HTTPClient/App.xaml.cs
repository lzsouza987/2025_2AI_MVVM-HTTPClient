using Aula_MVVM_HTTPClient.Views;

namespace Aula_MVVM_HTTPClient
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new PostView();//TODO: Caso queira alterar a View Inicial. O local é aqui.
        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new AppShell());
        //}
    }
}