using System;

namespace SIGERE.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Estatus { get; set; } = "Activo";
        public DateTime FechaAlta { get; set; }

        /// <summary>
        /// @inv El estatus debe ser 'Activo' o 'Inactivo' y el rol 'Gerente' o 'Vendedor'.
        /// </summary>
        public bool EsInvarianteValido()
        {
            bool estatusValido = Estatus == "Activo" || Estatus == "Inactivo";
            bool rolValido = Rol == "Gerente" || Rol == "Vendedor";
            return estatusValido && rolValido && !string.IsNullOrWhiteSpace(NombreUsuario);
        }
    }
}
