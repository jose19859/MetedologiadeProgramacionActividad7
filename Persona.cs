/*
 * Creado por SharpDevelop.
 * Usuario: jose
 * Fecha: 19/4/2026
 * Hora: 13:49
 * */
using System;

namespace ejercicio
{
    public class Persona : Student, IComparable
    {
        public string Nombre;
        public int Dni;
        private int score; 
        private static Random r = new Random();

        public Persona(string n, int d)
        {
            Nombre = n;
            Dni = d;
            score = 0;
        }

        //  IMPLEMENTACIÓN DE LA INTERFAZ STUDENT

        public string getName()
        {
            return this.Nombre;    
        }

        public int getDni()
        {
            return Dni;
        }

        public int yourAnswerIs(int question)
        {
        	if (question ==1) return this.Dni;
        	
        	
        	if (question ==2)
        	{
        		Random generador = new Random(this.Dni); 
        		return generador.Next(1, 11);
        	}
        	return 0;
        }

        public void setScore(int score)
        {
            this.score = score;
        }

        public string showResult()
        {
            return this.Nombre + " obtuvo una calificacion de " + this.score;
        }

      

        public bool equals(Student student)
        {
            // Comparamos los DNI usando el casteo a Persona
            return this.Dni == ((Persona)student).getDni();
        }

        public bool lessThan(Student student)
        {
            return this.Dni < ((Persona)student).getDni();
        }

        public bool greaterThan(Student student)
        {
            return this.Dni > ((Persona)student).getDni();
        }

       

        public virtual bool SosMayorQue(IComparable c)
        { 
            return this.Dni > ((Persona)c).getDni();
        }
            
        public virtual bool SosMenorQue(IComparable c)
        { 
            return this.Dni < ((Persona)c).getDni();
        }
            
        public virtual bool SosIgualQue(IComparable c)
        { 
            return this.Dni == ((Persona)c).getDni();
        }
    }
}