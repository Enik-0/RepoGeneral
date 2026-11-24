using System;
using System.Collections.Generic;
using System.Text;

namespace Funciones
{
    public class Operaciones
    {
        public static float Sumar(float primeroNumero, float segundoNumero)
        {
            float resultado;
            resultado = primeroNumero + segundoNumero;

            return resultado;
        }

        public static float Restar(float primeroNumero, float segundoNumero)
        {
            float resultado;
            resultado = primeroNumero - segundoNumero;

            return resultado;
        }

        public static float Multiplicar(float primeroNumero, float segundoNumero)
        {
            float resultado;
            resultado = primeroNumero * segundoNumero;

            return resultado;
        }

        public static float Dividir(float primeroNumero, float segundoNumero)
        {
            float resultado;
            resultado = primeroNumero / segundoNumero;

            return resultado;
        }

        public static float calcularX1(float a, float b, float c)
        {
            float resultado;
            resultado = (-b + MathF.Sqrt(b * b - 4 * a * c)) / (2 * a);

            return resultado;
        }

        public static float calcularX2(float a, float b, float c)
        {
            float resultado;
            resultado = (-b - MathF.Sqrt(b * b - 4 * a * c)) / (2 * a);

            return resultado;
        }
    }
}
