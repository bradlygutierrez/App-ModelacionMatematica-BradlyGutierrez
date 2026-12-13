using Aplicacion.DTOs.Administracion;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Dominio.Entities;

namespace Aplicacion.AutoMapperConfig
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            #region Usuario
            CreateMap<Usuario, UsuarioDto>()
                .ForMember(destino =>
                destino.NombreRol,
                opt => opt.MapFrom(origen => origen.IdRolNavigation!.Descripcion)
                );

            CreateMap<UsuarioDto, Usuario>()
                .ForMember(destino =>
                destino.IdRolNavigation,
                opt => opt.Ignore()
                );
            #endregion

        }
    }
}
