/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 24/5/2026
 * Time: 08:51
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ejercicio
{
    // Eslabon de la cadena encargado de la lectura por Consola/Teclado
    public class LectorDeDatos : ManejadorDeDatos
    {
        private bool activarTeclado;

        public LectorDeDatos(bool activar)
        {
            this.activarTeclado = activar;
        }

        public override string ObtenerTexto(string mensaje)
        {
            if (this.activarTeclado)
            {
                Console.Write(mensaje);
                return Console.ReadLine();
            }
            
            // si esta apagado, pasa el pedido al siguiente eslabon (Archivo)
            if (this.siguiente != null) 
                return this.siguiente.ObtenerTexto(mensaje);
                
            return "";
        }

        public override int ObtenerNumero(string mensaje)
        {
            if (this.activarTeclado)
            {
                Console.Write(mensaje);
                return int.Parse(Console.ReadLine());
            }
            
            // si esta apagado, pasa el pedido al siguiente eslabon
            if (this.siguiente != null) 
                return this.siguiente.ObtenerNumero(mensaje);
                
            return 0;
        }
    }
}