using System.Collections.Generic;

namespace Compilador
{
    internal class ResultadoLexico
    {
        public List<Token> Tokens { get; } = new List<Token>();
        public List<string> Avisos { get; } = new List<string>();

        public void AgregarAviso(string mensaje)
        {
            Avisos.Add(mensaje);
        }
    }
}