
namespace TaskManager
{
    public partial class AppShell : Shell
    {
        public AppShell(MainPage mainPage)
        {
            InitializeComponent();

            MainPageContent.Content = mainPage;
        }
    }
}
