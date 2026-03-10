using System.Collections.Generic;

namespace Compilador
{
    internal class PalabrasReservadas
    {
        private readonly Dictionary<string, int> _mapa = new Dictionary<string, int>
{
    { "VAR", 102 },
    { "INTEGER", 103 },
    { "INT", 103 },    
    { "FLOAT", 104 },
    { "IF", 105 },
    { "THEN", 106 },
    { "ELSE", 107 },
    { "WHILE", 108 },
    { "PRINT", 109 }   
};

        public int ObtenerToken(string lexema)
        {
            if (string.IsNullOrWhiteSpace(lexema))
                return 101;

            var clave = lexema.ToUpperInvariant();

            return _mapa.TryGetValue(clave, out int token)
                ? token
                : 101; // identificador
        }
    }
}