using AutoMapper;
using SyncloClient.Domain.Models;
using SyncloClient.Infrastructure.Entities;

namespace SyncloClient.Infrastructure.Mappings;

public class InfrastructureMappingProfile : Profile
{
    public InfrastructureMappingProfile()
    {
        CreateMap<Attendance, AttendanceDomain>()
            .ForMember(dest => dest.EmployeeFirstName, opt => opt.MapFrom(src => src.Employee.EmployeeFirstName))
            .ForMember(dest => dest.EmployeeLastName, opt => opt.MapFrom(src => src.Employee.EmployeeLastName))
            .ForMember(dest => dest.EmployeeEmail, opt => opt.MapFrom(src => src.Employee.EmployeeEmail))
            .ForMember(dest => dest.AttendanceStatusName, opt => opt.MapFrom(src => src.AttendanceStatus != null ? src.AttendanceStatus.AttendanceStatusName : null));

        CreateMap<AttendanceDomain, Attendance>()
            .ForMember(dest => dest.Employee, opt => opt.Ignore())
            .ForMember(dest => dest.AttendanceStatus, opt => opt.Ignore())
            .ForMember(dest => dest.Company, opt => opt.Ignore());
    }
}
