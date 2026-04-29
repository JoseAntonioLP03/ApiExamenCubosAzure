using ApiExamenCubosAzure.Data;
using ApiExamenCubosAzure.Models;
using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiExamenCubosAzure.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;
        private BlobServiceClient client; 


        public RepositoryCubos(CubosContext context, BlobServiceClient client)
        {
            this.context = context;
            this.client = client;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            List<Cubo> cubos = await context.Cubos.ToListAsync();

            BlobContainerClient containerClient = this.client.GetBlobContainerClient("cubosexamen");

            foreach (Cubo cubo in cubos)
            {
                    BlobClient blobClient = containerClient.GetBlobClient(cubo.Imagen);
                    cubo.Imagen = blobClient.Uri.AbsoluteUri;
            }

            return cubos;
        }

        public async Task<List<Cubo>> FindCubosXMarcaAsync(string marca)
        {
            List<Cubo> cubos = await this.context.Cubos
                .Where(c => c.Marca == marca)
                .ToListAsync();

            BlobContainerClient containerClient = this.client.GetBlobContainerClient("cubosexamen");

            foreach (Cubo cubo in cubos)
            {
                    BlobClient blobClient = containerClient.GetBlobClient(cubo.Imagen);
                    cubo.Imagen = blobClient.Uri.AbsoluteUri;
            }
            return cubos;
        }

        public async Task<UsuarioCubos> RegisterUsuarioAsync(int idUsuario, string nombre, string email, string password, string imagen, System.IO.Stream imageStream = null)
        {
            if (imageStream != null)
            {
                BlobContainerClient containerClient = this.client.GetBlobContainerClient("usuariosexamen");
                await containerClient.CreateIfNotExistsAsync(Azure.Storage.Blobs.Models.PublicAccessType.None);
                
                BlobClient blobClient = containerClient.GetBlobClient(imagen);
                await blobClient.UploadAsync(imageStream, overwrite: true);
            }

            UsuarioCubos user = new UsuarioCubos
            {
                IdUsuario = idUsuario, 
                Nombre = nombre,
                Email = email,
                Pass = password,
                Imagen = imagen
            };

            this.context.UsuarioCubos.Add(user);
            await this.context.SaveChangesAsync();

            return user;
        }

        public async Task<string> GetUserImageSasUriAsync(string imageName)
        {
            if (string.IsNullOrEmpty(imageName) || imageName == "default.jpg")
            {
                return imageName; // Devolver tal cual si está vacío o es la de por defecto
            }

            // Usar el contenedor correcto
            BlobContainerClient containerClient = this.client.GetBlobContainerClient("usuariosexamen");
            BlobClient blobClient = containerClient.GetBlobClient(imageName);

            // Generamos el Token SAS directamente sin hacer ExistsAsync() para ahorrar una petición
            // a la base de datos y asegurar que siempre genere la URL si el nombre existe.
            Azure.Storage.Sas.BlobSasBuilder sasBuilder = new Azure.Storage.Sas.BlobSasBuilder()
            {
                BlobContainerName = "usuariosexamen",
                BlobName = imageName,
                Resource = "b", 
                StartsOn = DateTimeOffset.UtcNow,
                ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
            };
            sasBuilder.SetPermissions(Azure.Storage.Sas.BlobSasPermissions.Read);

            return blobClient.GenerateSasUri(sasBuilder).ToString();
        }

        public async Task<UsuarioCubos> LoginUsuarioAsync(string email, string password)
        {
            return await this.context.UsuarioCubos
                .FirstOrDefaultAsync(x => x.Email == email && x.Pass == password);
        }

        public async Task<UsuarioCubos> FindUsuarioByIdAsync(int idUsuario)
        {
            return await this.context.UsuarioCubos
                .FirstOrDefaultAsync(x => x.IdUsuario == idUsuario);
        }

        public async Task<List<CompraCubos>> GetPedidosUsuarioAsync(int idUsuario)
        {
            return await this.context.ComprasCubos
                .Where(x => x.IdUsuario == idUsuario)
                .ToListAsync();
        }

        public async Task RealizarPedidoAsync(int idPedido , int idCubo, int idUsuario)
        {
            CompraCubos compra = new CompraCubos
            {
                IdPedido = idPedido, 
                IdCubo = idCubo,
                IdUsuario = idUsuario,
                FechaPedido = DateTime.UtcNow 
            };

            this.context.ComprasCubos.Add(compra);
            await this.context.SaveChangesAsync();
        }
    }
}
