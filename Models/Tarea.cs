using System.ComponentModel.DataAnnotations.Schema; // <<--- Agrega este using
using System.ComponentModel.DataAnnotations;
using System;

namespace SenaVueIntegration.Models
{
    // <<--- ¡AGREGA ESTA LÍNEA!
    [Table("Tareas")]
    public class Tarea
    {
        // La tabla se llama 'Tareas', pero el modelo es 'Tarea'
        [Key]
        public int Id { get; set; }

        // El resto de tus propiedades...
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public bool EstaCompletada { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}