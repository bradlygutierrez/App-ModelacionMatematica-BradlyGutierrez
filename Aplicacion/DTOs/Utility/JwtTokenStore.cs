using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicacion.DTOs.Utility
{
    public class JwtTokenStore
    {
        private static string _token;

        public static void SetToken(string token)
        {
            _token = token;
        }

        public static string GetToken()
        {
            return _token;
        }

        public static bool HasToken => !string.IsNullOrEmpty(_token);
    }
}
