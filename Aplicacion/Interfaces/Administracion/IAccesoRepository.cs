using Aplicacion.DTOs.Administracion;
using Aplicacion.DTOs.Utility;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicacion.Interfaces.Administracion
{
    public interface IAccesoRepository
    {
        Task<ResponseDto<UsuarioDto>> ObtenerCredenciales(LoginDto login);   //String username, String clave
                                                                             //Task<ResponseDto<RestablecerClaveDto>> RestablecerClave(String username, String UrlPlantillaCorreo = "");
                                                                             //Task<List<Menu>> ObtenerMenu(int idUsuario);
    }
}
