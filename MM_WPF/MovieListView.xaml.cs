using MM_WPF.Models;
using MM_WPF.View;
using System.Windows;

namespace MM_WPF
{
    /// <summary>
    /// Interaction logic for MovieListView.xaml
    /// </summary>
    public partial class MovieListView : Window
    {
        public MovieListView()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                MoviesListDataGrid.ItemsSource = App.MovieDBContext.Movies.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load movies.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddMovie addNewMovie = new(new Movie());
            addNewMovie.ShowDialog();
            LoadData();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Movie selectedMovie = (Movie)MoviesListDataGrid.SelectedItem;
            if (selectedMovie != null)
            {
                AddMovie movieToEdit = new(selectedMovie);
                movieToEdit.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("Please select a movie to edit.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MoviesListDataGrid.SelectedItem is Movie selectedMovie)
            {
                if (MessageBox.Show($"Delete '{selectedMovie.Title}'?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    App.MovieDBContext.Movies.Remove(selectedMovie);
                    App.MovieDBContext.SaveChanges();
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Please select a movie to delete.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
