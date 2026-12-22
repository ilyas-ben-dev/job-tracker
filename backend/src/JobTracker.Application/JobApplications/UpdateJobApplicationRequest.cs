using JobTracker.Domain.Enums;

namespace JobTracker.Application.JobApplications;

public record UpdateJobApplicationRequest(
	string JobTitle,
	ApplicationStatus Status,
	DateOnly? ApplicationDate,
	string? Link,
	int CompanyId);
