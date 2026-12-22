namespace JobTracker.Application.Companies;

public record UpdateCompanyRequest(
	string Name,
	string? Website);
