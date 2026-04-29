using ApiExamenCubosAzure.Helpers;
using ApiExamenCubosAzure.Models;
using ApiExamenCubosAzure.Repositories;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace ApiExamenCubosAzure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CubosController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperUsuarioToken helper;
        private BlobServiceClient client;

        public CubosController(RepositoryCubos repo, HelperUsuarioToken helper, BlobServiceClient client)
        {
            this.repo = repo;
            this.helper = helper;
            this.client = client; 
        }

        // MÉTODOS SIN TOKEN =============================================

        [HttpGet]
        public async Task<ActionResult<List<Cubo>>> GetCubos()
        {
            return await this.repo.GetCubosAsync();
        }

        [HttpGet("{marca}")]
        public async Task<ActionResult<List<Cubo>>> GetCubosXMarca(string marca)
        {
            return await this.repo.FindCubosXMarcaAsync(marca);
        }

        // Reto: Crear usuario + Subida a Blob Storage
        [HttpPost]
        [Route("CreateUsuario")]
        public async Task<ActionResult> CreateUsuario(
            [FromForm] int idUsuario,
            [FromForm] string nombre,
            [FromForm] string email,
            [FromForm] string password,
            IFormFile file) 
        {
            string nombreImagen = "default.jpg";
            System.IO.Stream stream = null;

            if (file != null)
            {
                nombreImagen = file.FileName;
                stream = file.OpenReadStream();
            }

            // Llamamos al repositorio que espera los campos separados junto al stream del archivo
            await this.repo.RegisterUsuarioAsync(
                idUsuario,
                nombre,
                email,
                password,
                nombreImagen,
                stream);

            return Ok();
        }

        // MÉTODOS PROTEGIDOS CON TOKEN =============================================

        [Authorize]
        [HttpGet]
        [Route("PerfilUsuario")]
        public async Task<ActionResult<UsuarioModel>> PerfilUsuario()
        {
            Claim claim = HttpContext.User.FindFirst("UserData");
            string jsonUsuarioCifrado = claim.Value;

            string jsonUsuarioDescifrado = HelperCifrado.DescifrarString(jsonUsuarioCifrado);
            UsuarioModel usuarioToken = JsonConvert.DeserializeObject<UsuarioModel>(jsonUsuarioDescifrado);

            // Obtener el usuario de base de datos para asegurar campos frescos y SAS Token generado
            UsuarioCubos usuario = await this.repo.FindUsuarioByIdAsync(usuarioToken.IdUsuario);
            if (usuario == null)
            {
                return NotFound();
            }

            UsuarioModel usuarioModel = new UsuarioModel
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Pass = usuario.Pass,
                Imagen = await this.repo.GetUserImageSasUriAsync(usuario.Imagen)
            };

            return usuarioModel;
        }

        [Authorize]
        [HttpGet]
        [Route("Pedidos")]
        public async Task<ActionResult<List<CompraCubos>>> PedidosUsuario()
        {
            Claim claim = HttpContext.User.FindFirst("UserData");
            string jsonUsuarioCifrado = claim.Value;
            string jsonUsuarioDescifrado = HelperCifrado.DescifrarString(jsonUsuarioCifrado);
            UsuarioModel usuario = JsonConvert.DeserializeObject<UsuarioModel>(jsonUsuarioDescifrado);

            return await this.repo.GetPedidosUsuarioAsync(usuario.IdUsuario);
        }

        [Authorize]
        [HttpPost]
        [Route("RealizarPedido{idPedido}/{idCubo}")]
        public async Task<ActionResult> RealizarPedido(int idPedido ,int idCubo)
        {
            Claim claim = HttpContext.User.FindFirst("UserData");
            string jsonUsuarioCifrado = claim.Value;
            string jsonUsuarioDescifrado = HelperCifrado.DescifrarString(jsonUsuarioCifrado);
            UsuarioModel usuario = JsonConvert.DeserializeObject<UsuarioModel>(jsonUsuarioDescifrado);

            await this.repo.RealizarPedidoAsync(idPedido,idCubo, usuario.IdUsuario);
            return Ok();
        }

    }
}
