/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 23/5/2026
 * Time: 16:35
 */
using System;

namespace ejercicio
{
    public class AlumnoProxy : Student, IComparable
    {
        private Student alumnoReal = null;
        private int tipoAlumno;
        private string nombre;
        private int dni;
        private int score;

        public AlumnoProxy(string nombre, int dni, int tipoAlumno)
        {
            this.nombre = nombre;
            this.dni = dni;
            this.tipoAlumno = tipoAlumno;
        }

        public string getName()
        {
            return this.nombre;
        }

        public int yourAnswerIs(int question)
        {
            if (alumnoReal == null)
            {
                alumnoReal = (Student)new Persona(this.nombre, this.dni);
            }
            return alumnoReal.yourAnswerIs(question);
        }

        public void setScore(int score)
        {
            this.score = score;
            if (alumnoReal != null)
            {
                alumnoReal.setScore(score);
            }
        }

        public string showResult()
        {
            if (alumnoReal == null)
            {
                alumnoReal = (Student)new Persona(this.nombre, this.dni);
            }
            return alumnoReal.showResult();
        }

      

        public bool equals(Student student)
        {
            return this.dni == student.yourAnswerIs(1);
        }

        public bool lessThan(Student student)
        {
            return this.score < student.yourAnswerIs(2);
        }

        public bool greaterThan(Student student)
        {
            return this.score > student.yourAnswerIs(2);
        }

//metodo para IComparable

        public bool SosMayorQue(IComparable con)
        {
            return this.greaterThan((Student)con);
        }

        public bool SosMenorQue(IComparable con)
        {
            return this.lessThan((Student)con);
        }

        public bool SosIgualQue(IComparable con)
        {
            return this.equals((Student)con);
        }
    }
}