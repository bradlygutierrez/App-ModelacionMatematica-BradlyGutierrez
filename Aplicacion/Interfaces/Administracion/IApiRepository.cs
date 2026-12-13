using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicacion.Interfaces.Administracion
{
    public interface IApiRepository
    {
        Task<String> ObtenerToken();

    }
}
