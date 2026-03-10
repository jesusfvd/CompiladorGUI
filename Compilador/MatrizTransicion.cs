using System;

namespace Compilador
{
    internal class MatrizTransicion
    {
        // Columnas: 0:Letra, 1:Dígito, 2:Espacio, 3:Punto(.), 4:Símbolos, 5:Otro
        private readonly int[,] _matriz =
        {
            //  L,  D, ESP,  ., SYM, OTR
            { 1,  2,   0, 501,  4, 501 }, // Estado 0: Inicio
            { 1,  1, 100, 100, 100, 100 }, // Estado 1: ID / Palabras
            { 501, 2, 200,  3, 200, 200 }, // Estado 2: Entero (si ve punto va al 3)
            { 501, 3, 300, 501, 300, 300 }, // Estado 3: Leyendo Real (Float)
            { 400, 400, 400, 400, 400, 400 } // Estado 4: Símbolos
        };

        public int ObtenerColumna(char c)
        {
            if (char.IsLetter(c) || c == '_') return 0;
            if (char.IsDigit(c)) return 1;
            if (char.IsWhiteSpace(c)) return 2;
            if (c == '.') return 3;

            string simbolos = ";=/+-*><:(){},";
            if (simbolos.Contains(c)) return 4;

            return 5;
        }

        public int SiguienteEstado(int estado, int columna)
        {
            // Ahora aceptamos hasta el estado 4
            if (estado < 0 || estado > 4)
                throw new ArgumentOutOfRangeException(nameof(estado));

            return _matriz[estado, columna];
        }
    }
}