/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 24/5/2026
 * Time: 09:51
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ejercicio
{
    class Program
    {
        public static void Main(string[] args)
        {            
        //configuramos cadena (EJE 1, 3 Y 4)
            
            // eslabon de teclado (empieza apagado para el azar)
            
            LectorDeDatos eslabonTeclado = new LectorDeDatos(false);
            
            // eslabones singletons puros (eje 4)
            
            LectorDeArchivos eslabonArchivo = LectorDeArchivos.GetInstance();
            GeneradorDeDatosAleatorio eslabonAzar = GeneradorDeDatosAleatorio.GetInstance();

            // conectamos la cadena: Teclado,Archivo,Azar
            
            eslabonTeclado.SetSiguiente(eslabonArchivo);
            eslabonArchivo.SetSiguiente(eslabonAzar);

            // inicializamos el aula de la materia
            
            Aula aula = new Aula();
            aula.Comenzar();


            // 5 Alumnos con datos aleatorios (EJE 3) ---
            // hacemos q los eslabones para que la responsabilidad caiga al fondo (en el azar)
            eslabonTeclado = new LectorDeDatos(false); 
            eslabonArchivo.Configurar(false);          
            eslabonTeclado.SetSiguiente(eslabonArchivo); // reenganchamos

            // pasamos la cadena a la fabrica (eje 2)
            FabricaDeAlumnos fabricaAzar = new FabricaDeAlumnos(eslabonTeclado);
            
            for (int i = 0; i < 5; i++)
            {
                Student aluNormal = (Student)fabricaAzar.crearAleatorio();
                aula.NuevoAlumno(aluNormal);
            }


            // 2 AlumnoMuyEstudioso desde teclado (EJE 3) ---
            // creamos un eslabon con teclado activo para que la cadena corte ahi
            LectorDeDatos eslabonTecladoActivo = new LectorDeDatos(true); 
            FabricaDeAlumnos fabricaTeclado = new FabricaDeAlumnos(eslabonTecladoActivo);
            
            Console.WriteLine(" ingresamos 2 alumnos por teclado  ");
            for (int i = 0; i < 2; i++)
            {
                // usamos el metodo de ingreso manual, por consola 
           
                Student aluKbd = (Student)fabricaTeclado.crearPorTeclado();
                aula.NuevoAlumno(aluKbd);
            }


            // AlumnoCompuesto con 5 alumnos de archivo (EJE 3)
           
            eslabonArchivo.Configurar(true); 
            
            // saltamos la entrada por teclado para que el pedido vaya directo al lector de archivos
            LectorDeDatos eslabonSaltarTeclado = new LectorDeDatos(false); 
            eslabonSaltarTeclado.SetSiguiente(eslabonArchivo);

            FabricaDeAlumnos fabricaArchivo = new FabricaDeAlumnos(eslabonSaltarTeclado);
            
            
            AlumnoCompuesto compuesto = new AlumnoCompuesto();
            
            for (int i = 0; i < 5; i++)
            {
                Student aluFile = (Student)fabricaArchivo.crearDesdeArchivo();
                compuesto.AgregarHijo(aluFile);
            }
            
            
            aula.NuevoAlumno(compuesto);


            
            Console.WriteLine(" usamos  chain of responsability Y singleton ");
            aula.ClaseLista();

            Console.WriteLine("\nPresione una tecla para terminar...");
            Console.ReadKey();
        }
    }
}