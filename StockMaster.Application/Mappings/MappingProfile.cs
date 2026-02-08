using AutoMapper;
using StockMaster.Application.DTOs;
using StockMaster.Domain.Entities;

namespace StockMaster.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Asset, AssetDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))

                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<AssetAssignment, AssignmentDto>()
                .ForMember(dest => dest.AssetName, opt => opt.MapFrom(src => src.Asset.Name))
                .ForMember(dest => dest.SerialNumber, opt => opt.MapFrom(src => src.Asset.SerialNumber))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName)) 
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Employee.Department));
        }
    }
}
