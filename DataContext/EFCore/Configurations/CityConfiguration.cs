using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class CityConfiguration: IEntityTypeConfiguration<City>
	{
		public void Configure(EntityTypeBuilder<City> builder)
		{
			builder.HasMany(c => c.WeatherConditions)
				.WithMany(wc => wc.Cities)
				.UsingEntity<CityWeatherData>(
					j => j
						.HasOne(pt => pt.WeatherCondition)
						.WithMany(t => t.CityWeatherData)
						.HasForeignKey(pt => pt.WeatherConditionId),
					j => j
						.HasOne(pt => pt.City)
						.WithMany(t => t.CityWeatherData)
						.HasForeignKey(pt => pt.CityId),
					j =>
					{
						j.HasKey(t => new { t.CityId, t.WeatherConditionId });
						j.Property(t => t.Temperature).IsRequired();
					}
					);
		}
	}
}
