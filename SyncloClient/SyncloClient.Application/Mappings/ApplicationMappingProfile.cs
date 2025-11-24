using AutoMapper;
using SyncloClient.Application.DTOs.Request;
using SyncloClient.Application.DTOs.Response;
using SyncloClient.Domain.Models;

namespace SyncloClient.Application.Mappings;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<AttendanceCreateRequestDTO, AttendanceDomain>();
        CreateMap<AttendanceUpdateRequestDTO, AttendanceDomain>();
        CreateMap<AttendanceDomain, AttendanceResponseDTO>();
    }
}
