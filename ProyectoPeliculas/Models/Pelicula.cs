using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ProyectoPeliculas.Models
{
    public class Pelicula
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El director es obligatorio")]
        public string Director { get; set; }

        [Range(1900, 2100, ErrorMessage = "El año debe ser válido")]
        public int AnioEstreno { get; set; }

        [Required(ErrorMessage = "Agrega una sinopsis")]
        [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
        public string Sinopsis { get; set; }

        public string? ImagenRuta { get; set; }
    }
}
