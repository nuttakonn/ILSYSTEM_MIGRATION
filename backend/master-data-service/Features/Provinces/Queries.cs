using MediatR;
using MasterData.API.Data;

namespace MasterData.API.Features.Provinces;

public record GetProvincesQuery() : IRequest<IEnumerable<ProvinceDto>>;

public record GetProvinceByIdQuery(int Id) : IRequest<ProvinceDto?>;

public class GetProvincesHandler : IRequestHandler<GetProvincesQuery, IEnumerable<ProvinceDto>>
{
    private readonly IProvinceRepository _repository;

    public GetProvincesHandler(IProvinceRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProvinceDto>> Handle(GetProvincesQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync();
    }
}

public class GetProvinceByIdHandler : IRequestHandler<GetProvinceByIdQuery, ProvinceDto?>
{
    private readonly IProvinceRepository _repository;

    public GetProvinceByIdHandler(IProvinceRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProvinceDto?> Handle(GetProvinceByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(request.Id);
    }
}
