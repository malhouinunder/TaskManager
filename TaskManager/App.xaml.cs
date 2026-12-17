
using TaskManager.Data;

namespace TaskManager
{
    public partial class App : Application
    {
        private readonly AppShell _appShell;

        public App(
            DatabaseInitializer databaseInitializer,
            AppShell appShell)
        {
            InitializeComponent();

            databaseInitializer.Initialize();

            _appShell = appShell;
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            return new Window(_appShell);
        }
    }
}
