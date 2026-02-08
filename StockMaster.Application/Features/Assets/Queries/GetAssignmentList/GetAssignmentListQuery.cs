using MediatR;
using StockMaster.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Application.Features.Assets.Queries.GetAssignmentList
{
    public class GetAssignmentListQuery : IRequest<List<AssignmentDto>>
    {
    }
}
