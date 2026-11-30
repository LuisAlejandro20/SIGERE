using System;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace SIGERE.DataAccess
{
    /// <summary>
    /// Centraliza la creación de conexiones a SIGERE_DB sin credenciales hardcodeadas.
    /// </summary>
    public static class ConexionBD
    {
        private const string NombreCadena = "SIGERE_DB";
        private const string VariableEntorno = "SIGERE_CONNECTION_STRING";

        /// <summary>
        /// Obtiene la cadena de conexión desde variable de entorno o App.config.
        /// @pre Debe existir la variable de entorno SIGERE_CONNECTION_STRING o la entrada SIGERE_DB en App.config.
        /// @post Retorna una cadena de conexión no vacía.
        /// </summary>
        public static string ObtenerCadenaConexion()
        {
            string? csEnv = Environment.GetEnvironmentVariable(VariableEntorno);
            if (!string.IsNullOrWhiteSpace(csEnv))
                return csEnv;

            string? csConfig = ConfigurationManager.ConnectionStrings[NombreCadena]?.ConnectionString;
            if (!string.IsNullOrWhiteSpace(csConfig))
                return csConfig;

            throw new InvalidOperationException(
                "No se encontró la cadena de conexión 'SIGERE_DB' en App.config ni en la variable de entorno.");
        }

        public static SqlConnection CrearConexion()
        {
            return new SqlConnection(ObtenerCadenaConexion());
        }
    }
}