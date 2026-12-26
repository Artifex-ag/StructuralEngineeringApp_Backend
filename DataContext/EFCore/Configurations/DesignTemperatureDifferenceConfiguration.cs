using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class DesignTemperatureDifferenceConfiguration: IEntityTypeConfiguration<DesignTemperatureDifference>
	{
		public void Configure(EntityTypeBuilder<DesignTemperatureDifference> builder)
		{
			builder.HasKey(d => d.Id);
			builder.Property(d => d.Title).IsRequired();
			builder.Property(d => d.WallValue)
					.HasColumnType("varchar(30)")
					.IsRequired();
			builder.Property(d => d.RoofValue)
					.HasColumnType("varchar(30)")
					.IsRequired();
			builder.Property(d => d.SlabValue).IsRequired();
		}
	}
}
