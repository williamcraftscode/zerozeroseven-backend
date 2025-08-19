using AutoMapper;
using Backend.DTOs;
using Backend.Entities;
public class PingMappingProfile : Profile
{
    public PingMappingProfile()
    {
        CreateMap<CreatePingDTO, Ping>();
        CreateMap<CreateResponsePingDTO, ResponsePing>();
        CreateMap<Ping, PingResponseDTO>().ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()));
        CreateMap<ResponsePing, PingResponseDTO>().ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()));

    }
}