/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 29/4/2026
 * Time: 15:18
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ejercicio
{
	/// <summary>
	/// Description of AlumnoMuyEstudioso.
	/// </summary>
	public class AlumnoMuyEstudioso : Alumnos
	{
		public AlumnoMuyEstudioso(string n,int d,int l,double p): base(n,d,l,p)
		{
			
		}
		public override int responderPreguntas(int preguntas)
		{
			return preguntas % 3;
		}
	}
}
