using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class CoeffNConfiguration: IEntityTypeConfiguration<CoeffN>
	{
		public void Configure(EntityTypeBuilder<CoeffN> builder)
		{
			builder.HasKey(cn => cn.Id);
			builder.Property(cn => cn.Title).IsRequired();
			builder.Property(cn => cn.Value).IsRequired();
			builder.Property(cn => cn.IsWall).IsRequired();
			builder.Property(cn => cn.IsRoof).IsRequired();
			builder.Property(cn => cn.IsSlab).IsRequired();
		}
	}
}
