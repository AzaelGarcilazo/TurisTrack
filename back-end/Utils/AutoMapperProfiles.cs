using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using back_end.DTOs;
using back_end.Models;

namespace back_end.Utils
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<CategoriaDTOCrear, Categoria>().ReverseMap();
            CreateMap<Categoria, CategoriaDTO>().ReverseMap();

            CreateMap<UsuarioDTOCrear, Usuario>().ReverseMap();
            CreateMap<Usuario, UsuarioDTO>().ReverseMap();

            CreateMap<LugarTuristicoDTOCrear, LugarTuristico>();
            CreateMap<LugarTuristico, LugarTuristicoDTO>();

            CreateMap<OpinionDTOCrear, Opinion>()
                .ForMember(dest => dest.Fechaopinion, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<Opinion, OpinionDTO>();

            CreateMap<VisitaDTOCrear, Visita>().ReverseMap();
            CreateMap<Visita, VisitaDTO>().ReverseMap();
        }
    }
}