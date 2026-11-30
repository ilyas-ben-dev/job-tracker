
using JobTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobTracker.Infrastructure.Persistence.Configurations
{
	internal class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
	{
		public void Configure(EntityTypeBuilder<JobApplication> builder)
		{
			builder.Property(j => j.JobTitle).IsRequired().HasMaxLength(150);
			builder.Property(j => j.Link).HasMaxLength(800);
			builder.Property(j => j.Status).HasConversion<String>().HasMaxLength(30);
			builder
				.HasOne(j => j.Company)
				.WithMany(c => c.JobApplications)
				.HasForeignKey(j => j.CompanyId);

		}
	}
}
