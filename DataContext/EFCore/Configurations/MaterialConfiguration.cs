using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class MaterialConfiguration: IEntityTypeConfiguration<Material>
	{
		public void Configure(EntityTypeBuilder<Material> builder)
		{
			builder.HasKey(m => m.Id);
			builder.Property(m => m.IsStandardMaterial).IsRequired();
			builder.Property(m => m.MaterialDescription).IsRequired();
			builder.Property(m => m.Density).IsRequired();
			builder.OwnsOne(m => m.ThermalConductivity,tc =>
			{
				tc.Property(p => p.A).IsRequired();
				tc.Property(p => p.B).IsRequired();
			});
			builder.OwnsOne(m => m.HeatAbsorption, ha =>
			{
				ha.Property(p => p.A).IsRequired();
				ha.Property(p => p.B).IsRequired();
			});
			builder.Property(m => m.WaterVaporPermeability).IsRequired();

			builder.HasOne(m => m.MaterialSubClass)
					.WithMany(msc => msc.Materials)
					.HasForeignKey(m => m.MaterialSubClassId)
					.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(m => m.MaterialClass)
					.WithMany(mc => mc.Materials)
					.HasForeignKey(m => m.MaterialClassId)
					.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(m => m.MaterialCategory)
					.WithMany(mcat => mcat.Materials)
					.HasForeignKey(m => m.MaterialCategoryId)
					.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
