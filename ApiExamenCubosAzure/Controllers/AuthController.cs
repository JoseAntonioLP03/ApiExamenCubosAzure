using ApiExamenCubosAzure.Helpers;
using ApiExamenCubosAzure.Models;
using ApiExamenCubosAzure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiExamenCubosAzure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperActionOAuthService helper;
        private IConfiguration configuration;

        public AuthController(RepositoryCubos repo, HelperActionOAuthService helper, IConfiguration configuration)
        {
            this.repo = repo;
            this.helper = helper;
            this.configuration = configuration;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> Login(LoginModel model)
        {
            UsuarioCubos user = await this.repo.LoginUsuarioAsync(model.Correo, model.Password);
            if (user == null)
            {
                return Unauthorized();
            }
            else
            {
                SigningCredentials credentials = new SigningCredentials(this.helper.GetKeyToken(), SecurityAlgorithms.HmacSha256);

                UsuarioModel modelUser = new UsuarioModel
                {
                    IdUsuario = user.IdUsuario,
                    Nombre = user.Nombre,
                    Email = user.Email,
                    Pass = user.Pass,
                    Imagen = user.Imagen,
                };

                string jsonUser = JsonConvert.SerializeObject(modelUser);
                string jsonCifrado = HelperCifrado.CifrarString(jsonUser);

                Claim[] informacion = new[]
                {
                    new Claim("UserData", jsonCifrado),
                };

                JwtSecurityToken token = new JwtSecurityToken(
                    claims: informacion,
                    issuer: this.helper.Issuer,
                    audience: this.helper.Audience,
                    signingCredentials: credentials,
                    expires: DateTime.UtcNow.AddMinutes(20),
                    notBefore: DateTime.UtcNow);

                return Ok(new
                {
                    response = new JwtSecurityTokenHandler().WriteToken(token)
                });
            }
        }
    }
}
