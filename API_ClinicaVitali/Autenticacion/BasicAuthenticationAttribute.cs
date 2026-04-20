using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using System.Text;

namespace API_ClinicaVitali.Autenticacion
{
    public class BasicAuthenticationAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private const string Usuario = "admin";
        private const string Contrasena = "vitali2025";

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Basic "))
            {
                var token = authHeader.Substring("Basic ".Length).Trim();
                string credenciales;

                try
                {
                    credenciales = Encoding.UTF8.GetString(Convert.FromBase64String(token));
                }
                catch
                {
                    RetornarNoAutorizado(context);
                    return;
                }

                var partes = credenciales.Split(':', 2);

                if (partes.Length == 2 && partes[0] == Usuario && partes[1] == Contrasena)
                {
                    var claims = new[] { new Claim(ClaimTypes.Name, partes[0]) };
                    var identity = new ClaimsIdentity(claims, "Basic");
                    context.HttpContext.User = new ClaimsPrincipal(identity);
                    return;
                }
            }

            RetornarNoAutorizado(context);
        }

        private void RetornarNoAutorizado(AuthorizationFilterContext context)
        {
            context.Result = new JsonResult(new
            {
                codigo = 401,
                mensaje = "Acceso no autorizado. Verifica tu usuario y contraseña."
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }
    }
}
