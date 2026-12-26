using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class BuildingTypeConfiguration: IEntityTypeConfiguration<BuildingType>
	{
		public void Configure(EntityTypeBuilder<BuildingType> builder)
		{
			builder.HasKey(b => b.Id);
			builder.Property(b => b.Title).IsRequired();
			builder.Property(b => b.Temperature).IsRequired();
			builder.Property(b => b.Humidity).IsRequired();
		}
	}
}
