using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Pelicula> cartelera = new List<Pelicula>
            {

            new Pelicula(1, "Matrix", 120, 70),
            new Pelicula(2, "Inception", 140, 80),
            new Pelicula(3, "Toy Story", 90, 60)
            };
        

            Console.WriteLine("=== Cartelera de Cine ===");
            foreach (var p in cartelera) p.MostrarInfo();

            Console.WriteLine("Seleccione película por Id:");
            int idBoleto = int.Parse(Console.ReadLine());
            var pelicula = cartelera.FirstOrDefault(p => p.Id == idBoleto);

            Console.WriteLine("¿Cuántos boletos desea?");
            int cantidad = int.Parse(Console.ReadLine());

            Boleto boleto = new Boleto { IdBoleto = 1, Pelicula = pelicula, Cantidad = cantidad };
            boleto.MostrarBoleto();

        }
    }
}
