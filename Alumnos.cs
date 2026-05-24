/*
 * Creado por SharpDevelop.
 * Usuario: jose
 * Fecha: 29/3/2026
 * Hora: 17:57
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace ejercicio
{
	
	public class Alumnos : Persona, IComparable // clase alumnos hereda de la clase persona
	{
		public int Legajo {get;set;}
		public double Promedio {get;set;}
		public double Calificacion{get;set;}
		
		
		
		public static int Criterio=1;
		public Alumnos(string n,int d,int l,double p):base(n,d)
		{
			this.Nombre=n;
			this.Legajo =l;
			this.Dni =d;
			this.Promedio = p;
			this.Calificacion=0;
			
			
		}
		private static Random r =new Random();
		public virtual int responderPreguntas(int pregunta)
		{
			
			return r.Next(1,3);
		}
		
		public string mostrarCalificacion()
		{
			return this.Nombre + "\n" + this.Calificacion;
		}
		public  bool sosMayor(IComparable c)
		{
			Alumnos otro=(Alumnos)c;
			if (Criterio ==1)
				return this.Legajo > otro.Legajo;
				return this.Promedio >otro.Promedio;
		}
		public  bool sosMenor(IComparable c)
		{
			Alumnos otro=(Alumnos)c;
			if (Criterio ==1)
				return this.Legajo < otro.Legajo;
			else
				return this.Promedio< otro.Promedio;
		}
		public  bool sosIgual(IComparable c)
		{
			Alumnos otro=(Alumnos)c;
			if (Criterio ==1)
				return this.Legajo == otro.Legajo;
			else
				return this.Promedio== otro.Promedio;
		}
		
		
		
	}

}
