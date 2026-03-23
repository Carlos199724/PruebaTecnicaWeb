namespace PruebaTecnicaWeb.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        // LOGIN
        public string UsuarioNombre { get; set; }
        public string Contrasena { get; set; }
        public int IntentosFallidos { get; set; }
        public bool CuentaBloqueada { get; set; }

        // PERFIL
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }

        public string Nombres { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }

        public DateTime? FechaNacimiento { get; set; }
        public string Nacionalidad { get; set; }
        public string Sexo { get; set; }

        public string CorreoPrincipal { get; set; }
        public string CorreoSecundario { get; set; }

        public string TelefonoMovil { get; set; }
        public string TelefonoSecundario { get; set; }

        public string TipoContratacion { get; set; }
        public DateTime? FechaContratacion { get; set; }
    }
}