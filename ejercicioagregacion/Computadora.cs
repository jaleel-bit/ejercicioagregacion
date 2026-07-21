/*
 * Created by SharpDevelop.
 * User: AREA PROGRAMACION
 * Date: 21/07/2026
 * Time: 8:41
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace ejercicioagregacion
{
	/// <summary>
	/// Description of Computadora.
	/// </summary>
	public class Computadora
	{
		//atributos
		private String marca;
		private int discoGb;
		private int ramGb;
		private String procesador;
		private int tamañoPlg;
		private Impresora imp;
		private Escanner esc;
		private MemoUsb usb;
		//metodos
		public Computadora()
		{
			this.marca="";
			this.discoGb=0;
			this.ramGb=0;
			this.procesador="";
			this.tamañoPlg=0;
			this.imp=new Impresora();
			this.esc=new Escanner();
			this.usb=new MemoUsb();
		}
		public Computadora(String mar, int disco, int ram, String proc, int tam)
		{
			this.marca=mar;
			this.discoGb=disco;
			this.ramGb=ram;
			this.procesador=proc;
			this.tamañoPlg=tam;
			this.imp=new Impresora();
			this.esc=new Escanner();
			this.usb=new MemoUsb();
		}
		public Computadora(String mar, int disco, int ram, String proc, int tam, Impresora imp, Escanner esc, MemoUsb usb)
		{
			this.marca=mar;
			this.discoGb=disco;
			this.ramGb=ram;
			this.procesador=proc;
			this.tamañoPlg=tam;
			this.imp=imp;
			this.esc=esc;
			this.usb=usb;
		}
		
		public void leer(){
			Console.WriteLine("---Ingrese datos de computadora---");
			Console.WriteLine("Marca de computadora: ");
			this.marca=Console.ReadLine();
			Console.WriteLine("Capacidad disco duro: ");
			this.discoGb=int.Parse(Console.ReadLine());
			Console.WriteLine("Capacidad memoria ram: ");
			this.ramGb=int.Parse(Console.ReadLine());
			Console.WriteLine("Procesador: ");
			this.procesador=Console.ReadLine();
			Console.WriteLine("Tamaño pulgadas: ");
			this.tamañoPlg=int.Parse(Console.ReadLine());
			
		}
		//lee los ultmos tres datos adicionales 
		public void leerCompleto(){
			Console.WriteLine("---Ingrese datos de computadora---");
			Console.WriteLine("Marca de computadora: ");
			this.marca=Console.ReadLine();
			Console.WriteLine("Capacidad disco duro: ");
			this.discoGb=int.Parse(Console.ReadLine());
			Console.WriteLine("Capacidad memoria ram: ");
			this.ramGb=int.Parse(Console.ReadLine());
			Console.WriteLine("Procesador: ");
			this.procesador=Console.ReadLine();
			Console.WriteLine("Tamaño pulgadas: ");
			this.tamañoPlg=int.Parse(Console.ReadLine());
			this.imp.leer();
			this.esc.leer();
			this.usb.leer();
		}
		
		
		public void mostrar(){
			Console.WriteLine("---Computador---");
			Console.WriteLine("Marca: "+this.marca);
			Console.WriteLine("DiscoGb: "+this.discoGb);	
			Console.WriteLine("RamGb: "+this.ramGb);
			Console.WriteLine("Procesador: "+this.procesador);
			Console.WriteLine("Tamaño: "+this.tamañoPlg);
			
		}
		
		public void mostrarCompleto(){
			Console.WriteLine("---Computador---");
			Console.WriteLine("Marca: "+this.marca);
			Console.WriteLine("DiscoGb: "+this.discoGb);	
			Console.WriteLine("RamGb: "+this.ramGb);
			Console.WriteLine("Procesador: "+this.procesador);
			Console.WriteLine("Tamaño: "+this.tamañoPlg);
			this.imp.mostrar();
			this.esc.mostrar();
			this.usb.mostrar();
		}
		//getters y setters
		public string Marca {
			get { return marca; }
			set { marca = value;}
		}
		public int DiscoGb {
			get { return discoGb; }
			set { discoGb = value;}
		}
		public int RamGb {
			get { return ramGb; }
			set { ramGb = value;}
		}
		public string Procesador {
			get { return procesador; }
			set { procesador = value;}
		}
		public int TamañoPlg {
			get { return tamañoPlg; }
			set { tamañoPlg = value;}
		}
	}
}
