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
	/// Description of Impresora.
	/// </summary>
	public class Impresora
	{
		//atributos
		private String marca;
		private int nroHojas;
		
		//metodos
		public Impresora()
		{
			this.marca="";
			this.nroHojas=0;
		}
		public Impresora(String mar, int num)
		{
			this.marca=mar;
			this.nroHojas=num;
		}
		public void leer(){
			Console.WriteLine("---Ingrese impresora---");
			Console.WriteLine("Marca de impresora");
			this.marca=Console.ReadLine();
			Console.WriteLine("Numero de hojas");
			this.nroHojas=int.Parse(Console.ReadLine());
		}
		public void mostrar(){
			Console.WriteLine("---Impresora---");
			Console.WriteLine("Marca: "+this.marca);
			Console.WriteLine("Numero de Hojs: "+this.nroHojas);
		}
		
		//getters
		
		public string Marca {
			get { return marca; }
			set { marca = value;}
		}
		public int NroHojas {
			get { return nroHojas; }
			set { nroHojas = value;}
		}
		
	}
}
