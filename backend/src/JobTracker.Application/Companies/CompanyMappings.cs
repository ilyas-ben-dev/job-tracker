
using JobTracker.Domain.Entities;

namespace JobTracker.Application.Companies;

public static class CompanyMappings
{
	public static CompanyResponse ToResponse(this Company company)
		=> new(company.Id, company.Name, company.Website);

	public static Company ToEntity(this CreateCompanyRequest request)
		=> new()
		{
			Name = request.Name,
			Website = request.Website
		};

	public static void UpdateEntity(this UpdateCompanyRequest request, Company company)
	{
		company.Name = request.Name;
		company.Website = request.Website;
	}
}
