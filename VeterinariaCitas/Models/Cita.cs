using System;
using System.ComponentModel.DataAnnotations;

namespace VeterinariaCitas.Models
{
    public class Cita
    {
        public int Id { get; set; }

        [Required]
        public string NombreCliente { get; set; }

        [Required]
        public string TipoMascota { get; set; }

        [Required]
        public DateTime FechaHora { get; set; }
    }
}
