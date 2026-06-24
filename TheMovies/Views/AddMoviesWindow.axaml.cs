using Avalonia.Controls;
using TheMovies.MainViewModel;
using TheMovies.ViewModel;

namespace TheMovies.MainViewModel
{

    public partial class AddMoviesWindow : Window
    {
        private MainViewModel _mainVm;

        public AddMoviesWindow(MainViewModel mainVm)
        {
            InitializeComponent();
            _mainVm = mainVm;
            DataContext = mainVm;
        }
    }
}
