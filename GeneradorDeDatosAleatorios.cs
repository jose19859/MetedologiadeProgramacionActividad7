/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 23/5/2026
 * Time: 16:37
 */
using System;

namespace ejercicio
{
    public class GeneradorDeDatosAleatorio : ManejadorDeDatos
    {
        // la variable estatica privada que guarda la unica copia
        private static GeneradorDeDatosAleatorio instancia = null;
        private Random random;

        // constructor privado: aca se cumple el singleton del eje 4
        private GeneradorDeDatosAleatorio()
        {
            this.random = new Random();
        }

        // metodo publico para obtener la misma instancia siempre
        public static GeneradorDeDatosAleatorio GetInstance()
        {
            if (instancia == null)
                instancia = new GeneradorDeDatosAleatorio();
            return instancia;
        }

       
        public int NumerosAleatorios(int max)
        {
            return this.random.Next(0, max + 1);
        }

        public string StringAleatorio(int cant)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            string resultado = "";
            for (int i = 0; i < cant; i++)
            {
                resultado += caracteres[this.random.Next(caracteres.Length)];
            }
            return resultado;
        }

        // --- metodos que usa la cadena de responsabilidades ---
        public override string ObtenerTexto(string mensaje)
        {
            return this.StringAleatorio(5);
        }

        public override int ObtenerNumero(string mensaje)
        {
            if (mensaje.ToLower().Contains("dni"))
                return this.random.Next(10000000, 99999999);
            
            return this.NumerosAleatorios(10);
        }
    }
}