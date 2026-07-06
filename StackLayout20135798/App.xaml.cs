using Microsoft.Extensions.DependencyInjection;

namespace StackLayout20135798
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new StackLayout();
        }
    }
}