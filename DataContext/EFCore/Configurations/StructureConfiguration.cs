using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class StructureConfiguration: IEntityTypeConfiguration<Structure>
	{
		public void Configure(EntityTypeBuilder<Structure> builder) 
		{
			builder.HasKey(s => s.Id);
			builder.Property(s => s.ProjectName).IsRequired();
			builder.Property(s => s.StructureName).IsRequired();
			builder.Property(s => s.StructureType).IsRequired();
			builder.Property(s => s.CreationDate).IsRequired();

			builder.HasOne(s => s.Region)
					.WithMany()
					.HasForeignKey(s => s.RegionId)
					.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(s => s.City)
					.WithMany()
					.HasForeignKey(s => s.CityId)
					.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(s => s.BuildingType)
					.WithMany()
					.HasForeignKey(s => s.BuildingTypeId)
					.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(s => s.CoeffAlphaB)
					.WithMany()
					.HasForeignKey(s => s.CoeffAlphaBId)
					.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(s => s.CoeffAlphaN)
					.WithMany()
					.HasForeignKey(s => s.CoeffAlphaNId)
					.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(s => s.CoeffN)
					.WithMany()
					.HasForeignKey(s => s.CoeffNId)
					.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
