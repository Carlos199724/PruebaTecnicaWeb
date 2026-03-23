using Microsoft.AspNetCore.Mvc;
using System;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

public class LoginController : Controller
{
    private readonly string connectionString = "Server=DESKTOP-HJQ8SEM\\SQLEXPRESS;Database=PruebaTecnicaDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // 🔹 GET: Login
    public IActionResult Index()
    {
        return View();
    }

    // 🔹 MÉTODO PARA ENVIAR CORREO
    private void EnviarCorreoBloqueo(string correoDestino, string nombre)
    {
        try
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("atonoma.carlos97@gmail.com"); // 👈 CAMBIA ESTO
            mail.To.Add(correoDestino);

            mail.Subject = "🔒 Cuenta bloqueada por seguridad";

            mail.Body = $@"
Hola {nombre},

Has excedido el número máximo de intentos fallidos (5).

Por seguridad, tu cuenta ha sido bloqueada durante 15 minutos.

Intenta nuevamente más tarde.

Si no fuiste tú, cambia tu contraseña inmediatamente.
";

            mail.IsBodyHtml = false;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("TU_CORREO@gmail.com", "jsrx ywia wxpc umpm"); // 👈 TU APP PASSWORD
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error enviando correo: " + ex.Message);
        }
    }

    // 🔹 POST: Login
    [HttpPost]
    public IActionResult Index(string usuario, string contrasena)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT * FROM Usuarios WHERE Usuario = @usuario";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@usuario", usuario);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                // 🔥 LEER DATOS
                int intentos = Convert.ToInt32(reader["IntentosFallidos"]);
                bool bloqueado = Convert.ToBoolean(reader["CuentaBloqueada"]);
                string passDB = reader["Contrasena"].ToString();
                DateTime? fechaBloqueo = reader["FechaBloqueo"] as DateTime?;

                string nombreCompleto =
                    reader["Nombres"].ToString() + " " +
                    reader["PrimerApellido"].ToString() + " " +
                    reader["SegundoApellido"].ToString();

                string correo = reader["CorreoPrincipal"].ToString();

                reader.Close();

                // 🔒 VALIDAR BLOQUEO
                if (bloqueado)
                {
                    if (fechaBloqueo.HasValue)
                    {
                        TimeSpan tiempoPasado = DateTime.Now - fechaBloqueo.Value;

                        if (tiempoPasado.TotalMinutes >= 15)
                        {
                            // 🔓 DESBLOQUEAR
                            string desbloquear = @"UPDATE Usuarios 
                                                   SET CuentaBloqueada = 0,
                                                       IntentosFallidos = 0,
                                                       FechaBloqueo = NULL
                                                   WHERE Usuario = @usuario";

                            SqlCommand cmdDesbloquear = new SqlCommand(desbloquear, conn);
                            cmdDesbloquear.Parameters.AddWithValue("@usuario", usuario);
                            cmdDesbloquear.ExecuteNonQuery();

                            intentos = 0;
                            bloqueado = false;
                        }
                        else
                        {
                            ViewBag.CuentaBloqueada = true;
                            return View();
                        }
                    }
                }

                // ✅ VALIDAR PASSWORD
                if (passDB == contrasena)
                {
                    string reset = "UPDATE Usuarios SET IntentosFallidos = 0 WHERE Usuario = @usuario";

                    SqlCommand cmdReset = new SqlCommand(reset, conn);
                    cmdReset.Parameters.AddWithValue("@usuario", usuario);
                    cmdReset.ExecuteNonQuery();

                    HttpContext.Session.SetString("Usuario", usuario);
                    HttpContext.Session.SetString("NombreCompleto", nombreCompleto);

                    return RedirectToAction("Perfil", "Usuario");
                }
                else
                {
                    intentos++;

                    if (intentos < 5)
                    {
                        ViewBag.ErrorUsuario = "Usuario incorrecto";
                        ViewBag.ErrorPassword = "Contraseña incorrecta";
                    }

                    if (intentos >= 5)
                    {
                        // 🚫 BLOQUEAR
                        string block = @"UPDATE Usuarios 
                                         SET IntentosFallidos = @intentos,
                                             CuentaBloqueada = 1,
                                             FechaBloqueo = GETDATE()
                                         WHERE Usuario = @usuario";

                        SqlCommand cmdBlock = new SqlCommand(block, conn);
                        cmdBlock.Parameters.AddWithValue("@intentos", intentos);
                        cmdBlock.Parameters.AddWithValue("@usuario", usuario);
                        cmdBlock.ExecuteNonQuery();

                        // 📬 ENVIAR CORREO
                        EnviarCorreoBloqueo(correo, nombreCompleto);

                        ViewBag.CuentaBloqueada = true;
                    }
                    else
                    {
                        string update = "UPDATE Usuarios SET IntentosFallidos = @intentos WHERE Usuario = @usuario";

                        SqlCommand cmdUpdate = new SqlCommand(update, conn);
                        cmdUpdate.Parameters.AddWithValue("@intentos", intentos);
                        cmdUpdate.Parameters.AddWithValue("@usuario", usuario);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    return View();
                }
            }
            else
            {
                reader.Close();

                ViewBag.ErrorUsuario = "Usuario incorrecto";
                ViewBag.ErrorPassword = "Contraseña incorrecta";

                return View();
            }
        }
    }

    // 🔥 KEEP ALIVE
    [HttpGet]
    public IActionResult KeepAlive()
    {
        return Ok();
    }

    // 🔴 LOGOUT
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
}