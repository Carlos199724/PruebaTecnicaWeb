using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using PruebaTecnicaWeb.Models;

public class UsuarioController : Controller
{
    private readonly string connectionString = "Server=DESKTOP-HJQ8SEM\\SQLEXPRESS;Database=PruebaTecnicaDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public IActionResult Perfil()
    {
        string username = HttpContext.Session.GetString("Usuario");

        if (username == null)
        {
            return RedirectToAction("Index", "Login");
        }

        Usuario user = new Usuario();

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Usuarios WHERE Usuario = @user";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@user", username);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                user.Nombres = dr["Nombres"]?.ToString();
                user.PrimerApellido = dr["PrimerApellido"]?.ToString();
                user.SegundoApellido = dr["SegundoApellido"]?.ToString();

                user.TipoDocumento = dr["TipoDocumento"]?.ToString();
                user.NumeroDocumento = dr["NumeroDocumento"]?.ToString();

                user.FechaNacimiento = dr["FechaNacimiento"] as DateTime?;
                user.Nacionalidad = dr["Nacionalidad"]?.ToString();
                user.Sexo = dr["Sexo"]?.ToString();

                user.CorreoPrincipal = dr["CorreoPrincipal"]?.ToString();
                user.CorreoSecundario = dr["CorreoSecundario"]?.ToString();

                user.TelefonoMovil = dr["TelefonoMovil"]?.ToString();
                user.TelefonoSecundario = dr["TelefonoSecundario"]?.ToString();

                user.TipoContratacion = dr["TipoContratacion"]?.ToString();
                user.FechaContratacion = dr["FechaContratacion"] as DateTime?;
            }
        }

        return View(user);
    }
}