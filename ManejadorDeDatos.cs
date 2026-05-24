/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 23/5/2026
 * Time: 20:20
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ejercicio
{
    public abstract class ManejadorDeDatos
    {
        protected ManejadorDeDatos siguiente;

        public void SetSiguiente(ManejadorDeDatos sig)
        {
            this.siguiente = sig;
        }

        // metodos para que los eslabones devuelvan los tipos nativos
        public abstract string ObtenerTexto(string mensaje);
        public abstract int ObtenerNumero(string mensaje);
    }
}