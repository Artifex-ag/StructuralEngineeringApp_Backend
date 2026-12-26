using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class CoeffAlphaNConfiguration: IEntityTypeConfiguration<CoeffAlphaN>
	{
		public void Configure(EntityTypeBuilder<CoeffAlphaN> builder)
		{
			builder.HasKey(can => can.Id);
			builder.Property(can => can.Title).IsRequired();
			builder.Property(can => can.Value).IsRequired();
			builder.Property(can => can.IsWall).IsRequired();
			builder.Property(can => can.IsRoof).IsRequired();
			builder.Property(can => can.IsSlab).IsRequired();
		}
	}
}
