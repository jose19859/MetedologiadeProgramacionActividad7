/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 23/5/2026
 * Time: 16:38
 */
using System;

namespace ejercicio
{
    public class FabricaDeAlumnos
    {
        private ManejadorDeDatos cadena;

        // constructor que recibe el inicio de la cadena (eje 2)
        public FabricaDeAlumnos(ManejadorDeDatos cadenaDeDatos)
        {
            this.cadena = cadenaDeDatos;
        }

        // genera un alumno proxy usando la cadena para el azar
        public IComparable crearAleatorio()
        {
            string nombreRandom = this.cadena.ObtenerTexto("generando nombre al azar...");
            int dni = this.cadena.ObtenerNumero("dni");
            
            int TipoAlumnoSorteado = this.cadena.ObtenerNumero("tipo random (1 a 2)");
            if (TipoAlumnoSorteado != 1 && TipoAlumnoSorteado != 2)
            {
                TipoAlumnoSorteado = 1; 
            }
            
            
            return (IComparable)new AlumnoProxy(nombreRandom, dni, TipoAlumnoSorteado);
        }

        // pide los datos delegando la operacion a la cadena 
        public IComparable crearPorTeclado()
        {
            string nom = this.cadena.ObtenerTexto("Ingrese el Nombre del Alumno: ");
            int d = this.cadena.ObtenerNumero("Ingrese el DNI: ");
            int t = this.cadena.ObtenerNumero("Ingrese Tipo (1: Comun, 2: Muy Estudioso): ");
            
            return (IComparable)new AlumnoProxy(nom, d, t);
        }

        // lee desde archivo usando la cadena (eje 3)
        public IComparable crearDesdeArchivo()
        {
            string nom = this.cadena.ObtenerTexto("leyendo nombre de archivo...");
            int d = this.cadena.ObtenerNumero("dni del archivo");
            
            return (IComparable)new AlumnoProxy(nom, d, 1);
        }
    }
}