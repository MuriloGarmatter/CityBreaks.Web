using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.Property(p => p.Name)
                   .HasMaxLength(150)
                   .HasColumnName("PropertyName");

            builder.HasData(
                new Property { Id = 1, Name = "Hotel Copacabana", PricePerNight = 350.00m, CityId = 1 },
                new Property { Id = 2, Name = "Pousada Pão de Açúcar", PricePerNight = 150.00m, CityId = 1 },
                new Property { Id = 3, Name = "Roma Centro Histórico", PricePerNight = 450.00m, CityId = 2 }
            );
        }
    }
}