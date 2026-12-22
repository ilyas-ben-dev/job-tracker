namespace JobTracker.Application.Companies;

public record CreateCompanyRequest(
	string Name,
	string? Website);
