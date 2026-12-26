using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class CoeffAlphaBConfiguration: IEntityTypeConfiguration<CoeffAlphaB>
	{
		public void Configure(EntityTypeBuilder<CoeffAlphaB> builder)
		{
			builder.HasKey(cab => cab.Id);
			builder.Property(cab => cab.Title).IsRequired();
			builder.Property(cab => cab.Value).IsRequired();
			builder.Property(cab => cab.IsWall).IsRequired();
			builder.Property(cab => cab.IsRoof).IsRequired();
			builder.Property(cab => cab.IsSlab).IsRequired();
		}
	}
}
