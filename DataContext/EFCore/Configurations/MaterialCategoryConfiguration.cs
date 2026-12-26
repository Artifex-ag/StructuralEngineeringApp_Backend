using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class MaterialCategoryConfiguration : IEntityTypeConfiguration<MaterialCategory>
	{
		public void Configure(EntityTypeBuilder<MaterialCategory> builder)
		{
			builder.HasKey(mcat => mcat.Id);
			builder.Property(mcat => mcat.Title).IsRequired();
		}
	}
}
