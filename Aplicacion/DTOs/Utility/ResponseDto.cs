

namespace Aplicacion.DTOs.Utility
{
    public class ResponseDto<T>
    {

        public bool Estado { get; set; }
        public T Data { get; set; }
        public object? Objeto { get; set; }
        public String Msg { get; set; }

    }
}
