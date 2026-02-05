using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCine
{
    internal class Pelicula
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Duracion { get; set; }
        public double Precio { get; set; }

        public Pelicula(int id, string nombre, int duracion, double precio)
        {
            Id = id;
            Nombre = nombre;
            Duracion = duracion;
            Precio = precio;
        }

        public void MostrarInfo() 
        {
            Console.WriteLine($"{Id}. {Nombre}({Duracion}min)-${Precio}");
        }
    }
}
