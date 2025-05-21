namespace MM_WPF.Models
{
    public enum MovieType
    {
        Unknown,
        Cinema,  // فیلم سینمایی
        Series   // سریال
    }
    public enum GenreType
    {
        Unknown,
        Action,
        Comedy,
        Drama,
        Horror,
        SciFi,
        Romance,
        Documentary,
        Animation,
        Thriller
    }
    public enum WatchStatus
    {
        Unknown,
        InProgress,
        Completed,
        Abandoned,
        Planned
    }
}
