using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_Escolar
{
    public class Libro
    {
        // Propiedades (Atributos del libro).
        public  string Codigo { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponible { get; set; }

        // Constructor de la clase Libro.
        public Libro(string codigo, string titulo, string autor)
        {
            Codigo = codigo;
            Titulo = titulo;
            Autor = autor;
            Disponible = true;
        }
    }
}
