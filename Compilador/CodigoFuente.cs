using System;
using System.Collections.Generic;
using System.Linq;

namespace Compilador
{
    public class CodigoFuente
    {
        private readonly List<string> _lineas;

        private CodigoFuente(List<string> lineas)
        {
            _lineas = lineas;
        }

        public static CodigoFuente DesdeTexto(string texto)
        {
            if (texto == null)
                texto = string.Empty;

            // Normalizar saltos de línea
            string textoNormalizado = texto
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");

            string[] arreglo = textoNormalizado.Split('\n');

            return new CodigoFuente(arreglo.ToList());
        }

        public int NumeroLineas => _lineas.Count;

        public string ObtenerLinea(int numeroLinea)
        {
            if (numeroLinea < 1 || numeroLinea > _lineas.Count)
                throw new ArgumentOutOfRangeException(nameof(numeroLinea));

            return _lineas[numeroLinea - 1];
        }
    }
}