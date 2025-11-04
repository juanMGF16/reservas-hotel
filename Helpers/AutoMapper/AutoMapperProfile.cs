using AutoMapper;
using Entity.Domain.Models.Hoteleria;
using Entity.DTOs.Auth;
using Entity.DTOs.Hoteleria.Default;
using Entity.DTOs.Hoteleria.Select;
using System;
using Telegram.Bot.Types;

namespace Helpers.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
         

            // ROL
            CreateMap<Rol, RolSelectDto>().ReverseMap();
            CreateMap<Rol, RolDto>().ReverseMap();

            // PERSONA
            CreateMap<Persona, PersonaSelectDto>().ReverseMap();
            CreateMap<Persona, PersonaDto>().ReverseMap();

            // USUARIO
            CreateMap<Usuario, UsuarioSelectDto>()
                 .ForMember(dest => dest.PersonaNombre, opt => opt.MapFrom(src => src.Persona.NombreCompleto))
                 .ForMember(dest => dest.HotelNombre, opt => opt.MapFrom(src => src.Hotel.Name))
                .ReverseMap();
            CreateMap<Usuario, UsuarioDto>().ReverseMap();

            // CLIENTE
            CreateMap<Cliente, ClienteSelectDto>()
                .ForMember(dest => dest.PersonaNombre, opt => opt.MapFrom(src => src.Persona.NombreCompleto))
                .ReverseMap();
            CreateMap<Cliente, ClienteDto>().ReverseMap();

            // EMPLEADO
            CreateMap<Empleado, EmpleadoSelectDto>()
                .ForMember(dest => dest.NombrePersona, opt => opt.MapFrom(src => src.Persona.NombreCompleto))
                .ReverseMap();
            CreateMap<Empleado, EmpleadoDto>().ReverseMap();

            // HOTEL
            CreateMap<Hotel, HotelSelectDto>().ReverseMap();
            CreateMap<Hotel, HotelDto>().ReverseMap();

            // HABITACION
            CreateMap<Habitacion, HabitacionSelectDto>()
                .ForMember(dest => dest.HotelNombre, opt => opt.MapFrom(src => src.Hotel.Name))

                .ReverseMap();
            CreateMap<Habitacion, HabitacionDto>().ReverseMap();

            // SERVICIO
            CreateMap<Servicio, ServicioSelectDto>().ReverseMap();
            CreateMap<Servicio, ServicioDto>().ReverseMap();

            // RESERVA
            CreateMap<Reserva, ReservaSelectDto>()
                .ForMember(dest => dest.NombreCliente, opt => opt.MapFrom(src => src.Cliente.Persona.NombreCompleto))
                .ReverseMap();
            CreateMap<Reserva, ReservaDto>().ReverseMap();

            // USUARIO ROL
            CreateMap<UsuarioRol, UsuarioRolSelectDto>()
                .ForMember(dest => dest.UsuarioNombre, opt => opt.MapFrom(src => src.Usuario.Persona.NombreCompleto))
                .ForMember(dest => dest.RolNombre, opt => opt.MapFrom(src => src.Rol.Name))
                .ReverseMap();
            CreateMap<UsuarioRol, UsuarioRolDto>().ReverseMap();

            CreateMap<ReservaServicio, ReservaServicioSelectDto>()
                 .ForMember(dest => dest.ReservaClienteNombre, opt => opt.MapFrom(src => src.Reserva.Cliente.Persona.NombreCompleto))
                 .ForMember(dest => dest.ServicioNombre, opt => opt.MapFrom(src => src.Servicio.Name))
                .ReverseMap();
            CreateMap<ReservaServicio, ReservaServicioDto>().ReverseMap();

            CreateMap<HabitacionReserva, HabitacionReservaSelectDto>()
                .ForMember(dest => dest.ReservaCliente, opt => opt.MapFrom(src => src.Reserva.Cliente.Persona.NombreCompleto))
                .ForMember(dest => dest.NumeroHabitacion, opt => opt.MapFrom(src => src.Habitacion.Numero))
               .ReverseMap();
            CreateMap<HabitacionReserva, HabitacionReservaDto>().ReverseMap();

            CreateMap<RegisterUserDto, Usuario>();
            CreateMap<RegisterUserDto, Persona>();
            //CreateMap<TouristicAttraction, TouristicAttractionApiDto>().ReverseMap();
        }

    }
}
