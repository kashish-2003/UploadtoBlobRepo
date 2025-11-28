using Azure.Storage.Blobs;
using BlobStorage.Models;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;
using BlobStorage.Models;

public class BlobController : Controller
{
    private readonly string connectionString = "DefaultEndpointsProtocol=https;AccountName=vaishnavistorage;AccountKey=d/lQJ0ZhenQeor3fln2KM1LGY2BXTP8zkUHdvW2lDNxajn2+Zmsu6saXmD84gAyLfKDxxklgjIzn+AStkB6gbg==;EndpointSuffix=core.windows.net";
    private readonly string containerName = "mycontainer";

    public IActionResult Upload()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Upload(FileUploadModel model)
    {
        if (model.File != null && model.File.Length > 0)
        {
            // Create blob client
            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Create the container if it doesn't exist
            await containerClient.CreateIfNotExistsAsync();

            // Upload file
            BlobClient blobClient = containerClient.GetBlobClient(model.File.FileName);

            using (var stream = model.File.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            ViewBag.Message = "File uploaded successfully!";
        }
        else
        {
            ViewBag.Message = "Please select a file.";
        }

        return View();
    }
}
