namespace JobTracker.Application.Companies;

public record CompanyResponse(
	int Id,
	string Name,
	string? Website
	);
