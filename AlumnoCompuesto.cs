/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 23/5/2026
 * Time: 16:41
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;

namespace ejercicio
{
    public class AlumnoCompuesto : Student, IComparable
    {
        private List<Student> hijos = new List<Student>();

        public void AgregarHijo(Student hijo) { this.hijos.Add(hijo); } // gestiona lista estudiantes
        public void EliminarHijo(Student hijo) { this.hijos.Remove(hijo); }

        public string getName()
        {
            string nombresTodos = "";
            foreach (Student hijo in hijos)
            {
                nombresTodos += hijo.getName() + ", ";
            }
            if (nombresTodos.EndsWith(", ")) // limpia cadena codigo y verifica , o espacio
                nombresTodos = nombresTodos.Substring(0, nombresTodos.Length - 2);
            return nombresTodos;
        }
	
        
        // interfaz student 
        
        public void setScore(int score)
        {
            foreach (Student hijo in hijos)
            {
                hijo.setScore(score);
            }
        }

        public string showResult()
        {
            string resultadoStr = "Resultados del Grupo Compuesto:\n";
            foreach (Student hijo in hijos)
            {
                resultadoStr += "\t- " + hijo.showResult() + "\n";
            }
            return resultadoStr;
        }

        public bool equals(Student student) 
        { 
            foreach (Student hijo in hijos)
            {
                if (hijo.equals(student)) return true;
            }
            return false; 
        }

        public bool lessThan(Student student) 
        { 
            foreach (Student hijo in hijos)
            {
                if (!hijo.lessThan(student)) return false;
            }
            return hijos.Count > 0; 
        }

        public bool greaterThan(Student student) 
        { 
            foreach (Student hijo in hijos)
            {
                if (!hijo.greaterThan(student)) return false;
            }
            return hijos.Count > 0; 
        }

        public int yourAnswerIs(int question)
        {
            if (hijos.Count == 0) return 0;

            
            int[] respuestas = new int[hijos.Count];
            for (int i = 0; i < hijos.Count; i++)
            {
                respuestas[i] = hijos[i].yourAnswerIs(question);
            }

            // Retornamos la respuesta del primer hijo como "representante" 
         
            return respuestas[0];
        }

        // Métodos de IComparable
        public bool SosMayorQue(IComparable con) { return this.greaterThan((Student)con); }
        public bool SosMenorQue(IComparable con) { return this.lessThan((Student)con); }
        public bool SosIgualQue(IComparable con) { return this.equals((Student)con); }

        // Métodos auxiliares
        public string getNombre() { return this.getName(); }
        public int responderPregunta() { return this.yourAnswerIs(1); }
        public void setCalificacion(int calificacion) { this.setScore(calificacion); }
        public void mostrarCalificacion() { Console.WriteLine(this.showResult()); }
    }
}