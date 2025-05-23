using MM_WPF.Models;
using System.IO;
using System.Windows;

namespace MM_WPF.View
{
    /// <summary>
    /// Interaction logic for AddMovie.xaml
    /// </summary>
    public partial class AddMovie : Window
    {
        Movie m = new();
        public AddMovie(Movie _m)
        {
            InitializeComponent();

            // Populate dropdowns
            GenreComboBox.ItemsSource = Enum.GetValues(typeof(GenreType));
            StatusComboBox.ItemsSource = Enum.GetValues(typeof(WatchStatus));

            m = _m;

            if (m.Id != Guid.Empty)
            {
                GenreComboBox.SelectedItem = m.Genre;
                StatusComboBox.SelectedItem = m.Status;
                TitleTextBox.Text = m.Title;
                NotesTextBox.Text = m.Notes;
                if (m.Type == MovieType.Cinema) { CinemaRadio.IsChecked = true; } else if (m.Type == MovieType.Series) { SeriesRadio.IsChecked = true; }
                GenreComboBox.SelectedItem = m.Genre;
                LastWatchedPicker.SelectedDate = m.LastWatched;
                MinuteWatchedTextBox.Text = m.MinuteWatched.ToString();
                StatusComboBox.SelectedItem = m.Status;
                RatingTextBox.Text = m.Rating.ToString();
                IsFavoriteCheckBox.IsChecked = m.IsFavorite;
                SeasonTextBox.Text = m.Season.ToString();
                EpisodeTextBox.Text = m.Episode.ToString();
                TotalSeasonsTextBox.Text = m.TotalSeasons.ToString();
                TotalMinutesTextBox.Text = m.TotalMinutes.ToString();
            }
        }

        private void TypeRadio_Checked(object sender, RoutedEventArgs e)
        {
            bool isSeries = SeriesRadio.IsChecked == true;

            TotalMinutesTextBox.IsEnabled = !isSeries;
            SeasonTextBox.IsEnabled = isSeries;
            EpisodeTextBox.IsEnabled = isSeries;
            TotalSeasonsTextBox.IsEnabled = isSeries;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) || LastWatchedPicker.SelectedDate == null || StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all required fields.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (m.Id == Guid.Empty) m.Id = Guid.NewGuid(); // Only if it's a new movie
            m.Title = TitleTextBox.Text;
            m.Type = CinemaRadio.IsChecked == true ? MovieType.Cinema : MovieType.Series;
            m.Genre = GenreComboBox.SelectedItem is GenreType genre ? genre : GenreType.Unknown;
            m.LastWatched = LastWatchedPicker.SelectedDate!.Value;
            m.LastUpdated = DateTime.Now;
            m.MinuteWatched = int.TryParse(MinuteWatchedTextBox.Text, out int minute) ? minute : 0;
            m.Notes = NotesTextBox.Text;
            m.Status = StatusComboBox.SelectedItem is WatchStatus status ? status : WatchStatus.Unknown;
            m.Rating = int.TryParse(RatingTextBox.Text, out int rating) ? rating : null;
            m.IsFavorite = IsFavoriteCheckBox.IsChecked == true;
            m.Season = int.TryParse(SeasonTextBox.Text, out int season) ? season : null;
            m.Episode = int.TryParse(EpisodeTextBox.Text, out int episode) ? episode : null;
            m.TotalSeasons = int.TryParse(TotalSeasonsTextBox.Text, out int totalSeasons) ? totalSeasons : null;
            m.TotalMinutes = int.TryParse(TotalMinutesTextBox.Text, out int totalMinutes) ? totalMinutes : null;

            try
            {
                var existing = App.MovieDBContext.Movies.FirstOrDefault(x => x.Id == m.Id);

                if (existing != null)
                    App.MovieDBContext.Movies.Update(m);  // Editing existing
                else
                    App.MovieDBContext.Movies.Add(m);     // Adding new

                App.MovieDBContext.SaveChanges();
                if (existing != null)
                    this.Close();
                MessageBox.Show("Movie saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save the movie.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChoosePosterButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Read the image as bytes
                    byte[] imageBytes = File.ReadAllBytes(openFileDialog.FileName);

                    // Assign to your model
                    m.PosterUrl = imageBytes;

                    // (Optional) Show preview
                    MessageBox.Show("Image selected successfully.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load image.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
