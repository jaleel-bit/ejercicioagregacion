/*
 * Created by SharpDevelop.
 * User: AREA PROGRAMACION
 * Date: 21/07/2026
 * Time: 8:42
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ejercicioagregacion
{
	/// <summary>
	/// Description of Escannerç.
	/// </summary>
	public class Escanner
	{
		//atributos
		private String marca;
		private String resolucion;
		
		//metodos
		public Escanner()
		{
			this.marca="";
			this.resolucion="";
			
		}
		public Escanner(String mar, String reso)
		{
			this.marca=mar;
			this.resolucion=reso;
			
		}
		public void leer(){
			Console.WriteLine("---Ingrese datos de Escanner---");
			Console.WriteLine("Marca de escanner");
			this.marca=Console.ReadLine();
			Console.WriteLine("Resolucion del escanner");
			this.resolucion=Console.ReadLine();
		}
		public void mostrar(){
			Console.WriteLine("---Escanner---");
			Console.WriteLine("Marca: "+this.marca);
			Console.WriteLine("Resolucion: "+this.resolucion);
		}
		
		//getters y setters
		public string Marca {
			get { return marca; }
			set { marca = value;}
		}
		
		public string Resolucion {
			get { return resolucion; }
			set { resolucion = value;}
		}
	}
}
