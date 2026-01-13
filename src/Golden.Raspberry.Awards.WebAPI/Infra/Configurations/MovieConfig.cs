using Golden.Raspberry.Awards.WebAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golden.Raspberry.Awards.WebAPI.Infra.Configurations
{
    public class MovieConfig : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.ToTable("movies");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Id).HasColumnName("id");
            builder.Property(m => m.Year).HasColumnName("year");
            builder.Property(m => m.Title).HasColumnName("title");
            builder.Property(m => m.Studio).HasColumnName("studio");
            builder.Property(m => m.Producer).HasColumnName("producer");
            builder.Property(m => m.Winner).HasColumnName("winner");
        }
    }
}
