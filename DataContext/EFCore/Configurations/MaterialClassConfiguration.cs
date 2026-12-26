using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class MaterialClassConfiguration: IEntityTypeConfiguration<MaterialClass>
	{
		public void Configure(EntityTypeBuilder<MaterialClass> builder)
		{
			builder.HasKey(mc => mc.Id);
			builder.Property(mc => mc.Title).IsRequired();
		}
	}
}
