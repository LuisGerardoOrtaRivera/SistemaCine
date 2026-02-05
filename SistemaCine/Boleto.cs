using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCine
{
    internal class Boleto
    {
        public int IdBoleto { get; set; }
        public Pelicula Pelicula { get; set; }
        public int Cantidad { get;set; }

        public Boleto(int idBoleto, Pelicula pelicula, int cantidad)
        {
            IdBoleto = idBoleto;
            Pelicula = pelicula;
            Cantidad = cantidad;
        }

        public Boleto() { }

        public double CalcularTotal() 
        {
            return Pelicula.Precio * Cantidad;
        }

        public void MostrarBoleto() 
        {
            Console.WriteLine($"Boleto: #{IdBoleto}");
            Console.WriteLine($"Pelicula: {Pelicula.Nombre}");
            Console.WriteLine($"Cantidad: {Cantidad}");
            Console.WriteLine($"Total: ${CalcularTotal()}");
        }
    }
}
