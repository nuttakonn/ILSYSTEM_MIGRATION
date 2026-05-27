using MediatR;
using MasterData.API.Data;

namespace MasterData.API.Features.Provinces;

public record CreateProvinceCommand(string Code, string NameTh, string NameEn, bool IsActive) : IRequest<int>;

public record UpdateProvinceCommand(int Id, string Code, string NameTh, string NameEn, bool IsActive) : IRequest;

public record DeleteProvinceCommand(int Id) : IRequest;

public class CreateProvinceHandler : IRequestHandler<CreateProvinceCommand, int>
{
    private readonly IProvinceRepository _repository;

    public CreateProvinceHandler(IProvinceRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(CreateProvinceCommand request, CancellationToken cancellationToken)
    {
        return await _repository.CreateAsync(request.Code, request.NameTh, request.NameEn, request.IsActive);
    }
}

public class UpdateProvinceHandler : IRequestHandler<UpdateProvinceCommand>
{
    private readonly IProvinceRepository _repository;

    public UpdateProvinceHandler(IProvinceRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(UpdateProvinceCommand request, CancellationToken cancellationToken)
    {
        await _repository.UpdateAsync(request.Id, request.Code, request.NameTh, request.NameEn, request.IsActive);
    }
}

public class DeleteProvinceHandler : IRequestHandler<DeleteProvinceCommand>
{
    private readonly IProvinceRepository _repository;

    public DeleteProvinceHandler(IProvinceRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(DeleteProvinceCommand request, CancellationToken cancellationToken)
    {
        await _repository.DeleteAsync(request.Id);
    }
}
