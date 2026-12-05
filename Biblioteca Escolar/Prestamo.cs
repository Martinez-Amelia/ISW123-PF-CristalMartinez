using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Biblioteca_Escolar
{
    public class Prestamo
    {
        // Constante para la multa por día de retraso.
        private const decimal Multa_Por_Dia = 50.0m;

        // Propiedades (Atributos del préstamo).
        public int IdPrestamo { get; set; }
        public string CodigoLibro { get; set; }
        public string NombreEstudiante { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public decimal Multa { get; set; }
        public string Estado { get; set; }
        
        // Constructor de la clase Prestamo.
        public Prestamo(int idPrestamo, string codigoLibro, string nombreEstudiante, DateTime fechaSalida)
        {
            IdPrestamo = idPrestamo;
            CodigoLibro = codigoLibro;
            NombreEstudiante = nombreEstudiante;
            FechaSalida = fechaSalida.Date;
            FechaDevolucion = fechaSalida.AddDays(7).Date;
            Multa = 0;
            Estado = "Activo";
        }

        // Método para registrar la devolución del libro y calcular la multa si es necesario.
        public void RegistrarDevolucion(DateTime fechaDevolucion)
        {
            FechaDevolucion = fechaDevolucion.Date;
            Estado = "Devuelto";
            if (FechaDevolucion > FechaSalida.AddDays(7))
            {
                int diasAtraso = (FechaDevolucion - FechaSalida.AddDays(7)).Days;
                Multa = diasAtraso * Multa_Por_Dia;
            }
            else
            {
                Multa = 0;
            }
        }
    }
}