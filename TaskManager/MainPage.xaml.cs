
using TaskManager.ViewModels;

namespace TaskManager
{
    public partial class MainPage : ContentPage
    {
        private readonly TaskListViewModel _viewModel;

        public MainPage(TaskListViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await _viewModel.LoadCategoriesAsync();
            await _viewModel.LoadTasksAsync();
        }
    }
}
