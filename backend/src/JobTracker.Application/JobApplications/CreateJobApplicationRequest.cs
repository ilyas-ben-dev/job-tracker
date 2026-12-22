using JobTracker.Domain.Enums;

namespace JobTracker.Application.JobApplications;

public record CreateJobApplicationRequest(
	string JobTitle,
	ApplicationStatus Status,
	DateOnly? ApplicationDate,
	string? Link,
	int CompanyId);
