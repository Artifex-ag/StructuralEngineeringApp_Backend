using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class RegionConfiguration : IEntityTypeConfiguration<Region>
	{
		public void Configure(EntityTypeBuilder<Region> builder)
		{
			builder.HasKey(r => r.Id);
			builder.Property(r => r.Name).IsRequired();
			
			builder.HasMany(r => r.Cities)
					.WithOne(c => c.Region)
					.HasForeignKey(c => c.RegionId)
					.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
