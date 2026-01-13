namespace Golden.Raspberry.Awards.WebAPI.Domain.Dto
{
    public sealed class WinnerDto
    {
        public string Producer { get; set; } = default!;

        public int Year { get; set; }
    }
}
