using System;
using System.Text;

namespace Compilador
{
    internal class AnalizadorLexico
    {
        private readonly MatrizTransicion _matriz;
        private readonly PalabrasReservadas _palabrasReservadas;

        public AnalizadorLexico()
        {
            _matriz = new MatrizTransicion();
            _palabrasReservadas = new PalabrasReservadas();
        }

        public ResultadoLexico Analizar(CodigoFuente fuente)
        {
            var resultado = new ResultadoLexico();
            resultado.AgregarAviso("LÉXICO INICIADO");

            try
            {
                for (int numLinea = 1; numLinea <= fuente.NumeroLineas; numLinea++)
                {
                    ProcesarLinea(fuente.ObtenerLinea(numLinea), numLinea, resultado);
                }
                resultado.AgregarAviso("LÉXICO FINALIZADO EXITOSAMENTE");
            }
            catch (Exception ex)
            {
                resultado.AgregarAviso("ERROR GRAVE EN LÉXICO: " + ex.Message);
            }

            return resultado;
        }

        private void ProcesarLinea(string lineaOriginal, int numLinea, ResultadoLexico resultado)
        {
            int estado = 0;
            var lexema = new StringBuilder();
            int token = 0;

            string linea = (lineaOriginal ?? string.Empty) + " ";

            for (int i = 0; i < linea.Length; i++)
            {
                char c = linea[i];
                int columna = _matriz.ObtenerColumna(c);
                int valorMatriz = _matriz.SiguienteEstado(estado, columna);

                if (valorMatriz == 0)
                {
                    estado = 0;
                    lexema.Clear();
                    token = 0;
                }
                else if (valorMatriz < 100)
                {
                    estado = valorMatriz;
                    lexema.Append(c);
                    token = 0;
                }
                else if (valorMatriz == 100)
                {
                    string lex = lexema.ToString();
                    token = _palabrasReservadas.ObtenerToken(lex);
                    resultado.Tokens.Add(new Token(token, lex, numLinea));
                    lexema.Clear();
                    estado = 0;
                    i--;
                }
                else if (valorMatriz == 200)
                {
                    string lex = lexema.ToString();
                    resultado.Tokens.Add(new Token(200, lex, numLinea));
                    lexema.Clear();
                    estado = 0;
                    i--;
                }
                else if (valorMatriz == 300) // CASO PARA NÚMEROS REALES
                {
                    string lex = lexema.ToString();
                    resultado.Tokens.Add(new Token(300, lex, numLinea));
                    lexema.Clear();
                    estado = 0;
                    i--;
                }
                else if (valorMatriz == 400) // CASO PARA SÍMBOLOS
                {
                    // Quitamos la línea de lexema.Append(c) que teníamos aquí
                    string lex = lexema.ToString();
                    resultado.Tokens.Add(new Token(400, lex, numLinea));
                    lexema.Clear();
                    estado = 0;
                    i--; // <- Agregamos esto para que retroceda y no se coma letras
                }
                else if (valorMatriz > 500)
                {
                    string mensaje = $"ERROR: En línea [{numLinea}] símbolo no reconocido: '{c}'";
                    resultado.AgregarAviso(mensaje);
                    estado = 0;
                    lexema.Clear();
                }
            }
        }
    }
}