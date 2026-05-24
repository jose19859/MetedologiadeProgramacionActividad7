/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 23/5/2026
 * Time: 16:31
 */
using System;
using System.IO;

namespace ejercicio
{
    public class LectorDeArchivos : ManejadorDeDatos 
    {
        private static LectorDeArchivos instancia = null;

        // Ruta del archivo
        private const string ruta_archivo = @"C:\Users\romer\Downloads\METODOLOGIA A DE LA PROGRAMACION-20260429T140710Z-3-001\METODOLOGIA A DE LA PROGRAMACION\ejercicio7\Datos.txt";
        
        private StreamReader lector_de_archivos;
        private bool activarArchivo;

        private LectorDeArchivos() : base() 
        {
            if (File.Exists(ruta_archivo))
            {
                this.lector_de_archivos = new StreamReader(ruta_archivo);
            }
            this.activarArchivo = false;
        }

        public static LectorDeArchivos GetInstance()
        {
            if (instancia == null)
                instancia = new LectorDeArchivos();
            return instancia;
        }

        public void Configurar(bool activar)
        {
            this.activarArchivo = activar;
        }

        public double numeroDesdeArchivo(double max) 
        {
            if (lector_de_archivos == null) return 0;
            string linea = lector_de_archivos.ReadLine();
            if (linea == null || !linea.Contains("\t")) return 0;

            // Extraemos la parte numérica y la limpiamos
            string parteNumerica = linea.Substring(0, linea.IndexOf('\t')).Trim();
            double valor = double.Parse(parteNumerica);
            
            return valor * max;
        }
        
        public string stringDesdeArchivo(int cant) 
        {
            if (lector_de_archivos == null) return "";
            string linea = lector_de_archivos.ReadLine();
            if (linea == null || !linea.Contains("\t")) return "";
            
            linea = linea.Substring(linea.IndexOf('\t') + 1);
            cant = Math.Min(cant, linea.Length);
            return linea.Substring(0, cant);
        }

        public override string ObtenerTexto(string mensaje)
        {
            if (this.activarArchivo && lector_de_archivos != null)
            {
                return this.stringDesdeArchivo(10);
            }
            
            if (this.siguiente != null)
                return this.siguiente.ObtenerTexto(mensaje);
                
            return "";
        }

        public override int ObtenerNumero(string mensaje)
        {
            if (this.activarArchivo && lector_de_archivos != null)
            {
                if (mensaje.ToLower().Contains("dni"))
                {
                    
                    return (int)this.numeroDesdeArchivo(1); 
                }
                return (int)this.numeroDesdeArchivo(1);
            }
            
            if (this.siguiente != null)
                return this.siguiente.ObtenerNumero(mensaje);
                
            return 0;
        }
    }
}