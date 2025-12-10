using Microsoft.Extensions.DependencyInjection;

namespace ContentPageDemoPage
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new MainPage();
        }
    }
}