namespace StudentHotel.Application.Modules.Jobs.Queries.Overview;

/// <summary>
/// The cards at the top of the job status page: one per job, with its schedule,
/// whether it is running now, its latest run and when it runs next.
/// </summary>
public sealed class GetJobsOverviewQuery : IRequest<List<GetJobsOverviewQueryDto>>
{
}
