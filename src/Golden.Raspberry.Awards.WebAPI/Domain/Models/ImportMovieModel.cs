namespace Golden.Raspberry.Awards.WebAPI.Domain.Models
{
    public sealed class ImportMovieModel
    {
        public int Year { get; set; }

        public string Title { get; set; } = default!;

        public string Studio { get; set; } = default!;

        public string Producer { get; set; } = default!;

        public bool Winner { get; set; }
    }
}
