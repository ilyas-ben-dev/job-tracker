using JobTracker.Domain.Enums;

namespace JobTracker.Application.JobApplications;

public record JobApplicationResponse(
	int Id,
	string JobTitle,
	ApplicationStatus Status,
	DateOnly? ApplicationDate,
	string? Link,
	int CompanyId,
	string CompanyName);
