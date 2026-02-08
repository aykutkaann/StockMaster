using AutoMapper;
using MediatR;
using StockMaster.Application.DTOs;
using StockMaster.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Queries.GetAssignmentList
{
    public class GetAssignmentListQueryHandler : IRequestHandler<GetAssignmentListQuery, List<AssignmentDto>>
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IMapper _mapper;

        public GetAssignmentListQueryHandler(IAssignmentRepository assignmentRepository, IMapper mapper)
        {
            _assignmentRepository = assignmentRepository;
            _mapper = mapper;
        }
        public async Task<List<AssignmentDto>> Handle(GetAssignmentListQuery request, CancellationToken cancellationToken)
        {
            // 1. İlişkili verilerle beraber çek (Include yapılmış hali)
            var assignments = await _assignmentRepository.GetAssignmentWithDetailsAsync();

            // 2. DTO'ya çevir
            return _mapper.Map<List<AssignmentDto>>(assignments);
        }
    }
}
