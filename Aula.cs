/*
 * Created by SharpDevelop.
 * User: romer
 * Date: 18/5/2026
 * Time: 14:05
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ejercicio
{
	/// <summary>
	/// Description of Aula.
	/// </summary>
	public class Aula // Receptor concreto del patrón Command
	{
		private Teacher teacher;
		
		public void Comenzar()
		{
			Console.WriteLine("Aula:iniciando la jornada escolar");
			this.teacher = new Teacher();
		}
		public void NuevoAlumno(Student a)
		{
			if (this.teacher !=null)
			{
				this.teacher.goToClass(a);
			}
		}
		public void ClaseLista()
		{
			if (this.teacher !=null)
			{
				this.teacher.teachingAClass();
			}
		}
	}
}
