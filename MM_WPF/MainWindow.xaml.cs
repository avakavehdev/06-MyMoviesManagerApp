using System.Windows;

namespace MM_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        protected override void OnActivated(EventArgs e)
        {
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                MoviesListDataGrid.ItemsSource = App.MovieDBContext.Movies.OrderByDescending(x => x.LastUpdated).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load movies.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnManage_Click(object sender, RoutedEventArgs e)
        {
            MovieListView movieList = new MovieListView();
            movieList.Show();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}