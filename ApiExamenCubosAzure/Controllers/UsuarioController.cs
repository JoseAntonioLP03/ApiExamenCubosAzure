using ApiExamenCubosAzure.Helpers;
using ApiExamenCubosAzure.Models;
using ApiExamenCubosAzure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiExamenCubosAzure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperUsuarioToken helper;

        public UsuarioController(RepositoryCubos repo, HelperUsuarioToken helper)
        {
            this.repo = repo;
            this.helper = helper;
        }

        [Authorize]
        [HttpGet("[action]")]
        public async Task<ActionResult<UsuarioCubos>> Perfil()
        {
            UsuarioModel user = this.helper.GetUsuario();
            return await this.repo.FindUsuarioByIdAsync(user.IdUsuario);
        }
    }
}
