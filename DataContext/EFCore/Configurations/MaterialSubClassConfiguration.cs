using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class MaterialSubClassConfiguration: IEntityTypeConfiguration<MaterialSubClass>
	{
		public void Configure(EntityTypeBuilder<MaterialSubClass> builder)
		{
			builder.HasKey(msc => msc.Id);
			builder.Property(msc => msc.Title).IsRequired();

			builder.HasOne(msc => msc.MaterialClass)
					.WithMany(mc => mc.MaterialSubClasses)
					.HasForeignKey(msc => msc.MaterialClassId)
					.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
