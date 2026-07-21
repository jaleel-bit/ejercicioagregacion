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
	public class MemoUsb
	{
		//atributos
		private String marca;
		private int capacidadGb;
		
		
		//metodos
		public MemoUsb()
		{
			this.marca="";
			this.capacidadGb=0;
			
		}
		public MemoUsb(String mar, int cap)
		{
			this.marca=mar;
			this.capacidadGb=cap;
			
		}
		public void leer(){
			Console.WriteLine("---Ingrese datos de la memoria Usb---");
			Console.WriteLine("Marca de la memoria Usb");
			this.marca=Console.ReadLine();
			Console.WriteLine("Capacidad de la memoria Usb");
			this.capacidadGb=int.Parse(Console.ReadLine());
		}
		public void mostrar(){
			Console.WriteLine("---Memoria USB---");
			Console.WriteLine("Marca: "+this.marca);
			Console.WriteLine("Capacidad en Gb: "+this.capacidadGb);
		}
		//getters
		public string Marca {
			get { return marca; }
			set { marca = value;}
		}
		public int CapacidadGb {
			get { return capacidadGb; }
			set { capacidadGb = value;}
		}
	}
}
