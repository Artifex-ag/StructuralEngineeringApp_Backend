using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class LayerConfiguration: IEntityTypeConfiguration<Layer>
	{
		public void Configure(EntityTypeBuilder<Layer> builder)
		{
			builder.HasKey(l => l.Id);

			builder.HasOne(l => l.Material)
					.WithMany()
					.HasForeignKey(l => l.MaterialId)
					.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(l => l.Structure)
					.WithMany(s => s.Layers)
					.HasForeignKey(l => l.StructureId)
					.OnDelete(DeleteBehavior.Cascade);
		}
	}
}
