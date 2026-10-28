namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.GetById;

public class GetContractByIdQuery : IRequest<GetContractByIdQueryDto>
{
    public required int Id { get; set; }
}
