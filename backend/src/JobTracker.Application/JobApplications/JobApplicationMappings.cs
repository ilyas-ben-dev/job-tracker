using JobTracker.Domain.Entities;

namespace JobTracker.Application.JobApplications;

public static class JobApplicationMappings
{
	public static JobApplicationResponse ToResponse(this JobApplication jobApplication)
		=> new(
			jobApplication.Id,
			jobApplication.JobTitle,
			jobApplication.Status,
			jobApplication.ApplicationDate,
			jobApplication.Link,
			jobApplication.CompanyId,
			jobApplication.Company.Name);

	public static JobApplication ToEntity(this CreateJobApplicationRequest request)
		=> new()
		{
			JobTitle = request.JobTitle,
			Status = request.Status,
			ApplicationDate = request.ApplicationDate,
			Link = request.Link,
			CompanyId = request.CompanyId
		};

	public static void UpdateEntity(this UpdateJobApplicationRequest request, JobApplication jobApplication)
	{
		jobApplication.JobTitle = request.JobTitle;
		jobApplication.Status = request.Status;
		jobApplication.ApplicationDate = request.ApplicationDate;
		jobApplication.Link = request.Link;
		jobApplication.CompanyId = request.CompanyId;
	}
}
