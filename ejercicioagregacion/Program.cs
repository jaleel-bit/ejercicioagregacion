using System;

namespace ejercicioagregacion
{
	class Program
	{
		public static void Main(string[] args)
		{
			/*
			Computadora comp1=new Computadora("dell",512,16,"intel",15);
			comp1.mostrar();
			Computadora comp2=new Computadora("hp",1024,32,"ryzen",20, new Impresora("hp",300), new Escanner("delux","alta"),new MemoUsb("hp",512));
			comp2.mostrarCompleto();

			//impresoras
			Impresora x=new Impresora("canon",500);
			Escanner y=new Escanner("delux","baja");
			MemoUsb z=new MemoUsb("sandisk",256);
			
			Computadora comp3=new Computadora("hp",1024,32,"ryzen",20, x, y, z);
			comp3.mostrar();
			comp3.mostrarCompleto();
			Console.ReadKey(true);
			*/
			
			//EN LA TIENDA SE VAN A INVENTARIAR LAS COMPUTADORAS E IMPRESORAS
			//SE TIENEN 5 IMPRESORAS, 2 ESCANNERS Y UNA MEMORIA USB
			
			//INSTANCIANDO 5 COMPUTADORAS EN UN VECTOR
			int n = 20;
			Computadora[] listaCompu=new Computadora[n];
			listaCompu[0]=new Computadora("asus",512,64,"ryzen",20);
			listaCompu[1]=new Computadora("vaio",256,32,"ryzen",21);
			listaCompu[2]=new Computadora("dell",1024,16,"ryzen",22);
			listaCompu[3]=new Computadora("toshiba",256,8,"ryzen",23);
			listaCompu[4]=new Computadora("hp",512,32,"ryzen",24);
			
			Impresora i1=new Impresora("canon",5000);
			Impresora i2=new Impresora("brother",8000);
			
			Escanner e1=new Escanner("lg","media");
			Escanner e2=new Escanner("lg","alta");
			
			MemoUsb u1=new MemoUsb("hp",32);
			
			
			Console.WriteLine("---Mostrando invenetario---");
			Console.WriteLine("---Computadoras---");
			mostrarListaCompus(listaCompu,5);
			Console.WriteLine("---Escanners---");
			i1.mostrar();
			i2.mostrar();
			Console.WriteLine("---Memorias USB---");
			u1.mostrar();
			
			//Añade una nueva computadora suelta al inventario
			Console.WriteLine("------Ejercicio--------");
			listaCompu[5]=new Computadora();
			listaCompu[5].leer();
			Console.WriteLine("-----Mostrando-----");
			mostrarListaCompus(listaCompu,6);
			
			//PREPARAR UNA OFERTA NAVIDEÑA,CONSTA DE UN COMPUTADOR, 1 IMPRESORA, 1 MEMORIA USB
			Computadora combo=new Computadora(listaCompu[4].Marca,listaCompu[4].DiscoGb,listaCompu[4].RamGb,listaCompu[4].Procesador,listaCompu[4].TamañoPlg, i1, e2,u1);
			Console.WriteLine("---------------oferta navideña-----------");
			combo.mostrarCompleto();
			Console.ReadKey(true);

		}
		
		static void mostrarListaCompus(Computadora[] listaCompu, int n)
		{
			for(int k=0;k<n;k++){
				listaCompu[k].mostrar();
			}
		}
	}
}