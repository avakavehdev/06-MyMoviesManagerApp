using MM_WPF.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media.Imaging;

namespace MM_WPF.Models
{
    public class Movie
    {
        [Key]
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public MovieType Type { get; set; }
        public GenreType Genre { get; set; } = GenreType.Unknown;
        public DateTime LastWatched { get; set; }
        public DateTime LastUpdated { get; set; }
        public int MinuteWatched { get; set; }
        public byte[]? PosterUrl { get; set; }
        [NotMapped]
        public BitmapImage? PosterPreview => ImageHelper.ByteArrayToImage(PosterUrl);  // Baraye namayeshe aks, ByteArray baiad tabdil she be aks (BitmapImage)
        [NotMapped]
        public string LastWatchInfo => $"S:{(Season == null ? 0 : Season)} E:{(Episode == null ? 0 : Episode)} W:{MinuteWatched}";

        // Optional additions
        public string? Notes { get; set; }
        public WatchStatus Status { get; set; } = WatchStatus.InProgress;
        public int? Rating { get; set; }  // 1–10
        public bool IsFavorite { get; set; }  // Worth reawatching --> make a list

        // Only for Series
        public int? Season { get; set; }
        public int? Episode { get; set; }
        public int? TotalSeasons { get; set; }

        // Only for Cinema
        public int? TotalMinutes { get; set; }
    }
}
