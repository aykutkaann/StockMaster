using MediatR;
using StockMaster.Application.Exceptions;
using StockMaster.Application.Interfaces;
using StockMaster.Domain.Entities;
using StockMaster.Domain.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;
namespace StockMaster.Application.Features.Assets.Commands.CreateAssignment
{
    public class CreateAssignmentCommandHandler : IRequestHandler<CreateAssignmentCommand, Guid>
    {
        private readonly IAssetRepository _assetRepository;
        private readonly IEmployeeRepository _emloyeeRepository;

        private readonly IGenericRepository<AssetAssignment> _assignmentRepository;

        public CreateAssignmentCommandHandler(
            IAssetRepository assetRepository,
            IEmployeeRepository employeeRepository,
            IGenericRepository<AssetAssignment> assignmentRepository)
        {
            _assetRepository = assetRepository;
            _emloyeeRepository = employeeRepository;
            _assignmentRepository = assignmentRepository;
        }

        public async Task<Guid> Handle(CreateAssignmentCommand request, CancellationToken cancellation)
        {
            Asset asset = await _assetRepository.GetByIdAsync(request.AssetId);
            if (asset == null)
                throw new NotFoundException(nameof(Asset), request.AssetId);

            if (asset.Status != AssetStatus.Available)
                throw new Exception($"'{asset.Name}' is not available!. Status '{asset.Status}'");

            Employee employee = await _emloyeeRepository.GetByIdAsync(request.EmployeeId);

            var assignment = new AssetAssignment
            {
                AssetId = asset.Id,
                EmployeeId = employee.Id,
                AssignedDate = DateTime.UtcNow,
                ReturnDate = null
            };

            asset.Status = AssetStatus.Assigned;

            await _assignmentRepository.AddAsync(assignment);
            await _assetRepository.UpdateAsync(asset);

            return assignment.Id;

        }
    }
}
