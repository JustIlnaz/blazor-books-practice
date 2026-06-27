    using BookApi.CustomAtributes;
    using Microsoft.AspNetCore.Http.HttpResults;
    using Microsoft.AspNetCore.Mvc;

    namespace BookApi.Controllers
    {
        [ApiController]
        [Route("[controller]")]
        public class ImageController
        {
            private readonly IWebHostEnvironment _environment;

            public ImageController(IWebHostEnvironment environment)
            { _environment = environment; }

            [HttpPost("BookImage")]
            [RoleAuthorize([1])]
            public async Task<IActionResult> UploadBookImage(IFormFile file)
            {
                try
                {
                    if (file == null || file.Length == 0)
                    {
                        return new BadRequestObjectResult(new
                        {
                            status = false,
                            message = "Файл не выбран"
                        });
                    }

                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "books");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileExtension = Path.GetExtension(file.FileName);
                    var fileName = $"{Guid.NewGuid()}{fileExtension}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var relativePath = $"/images/books/{fileName}";

                    return new OkObjectResult(new
                    {
                        status = true,
                        img = relativePath
                    });
                }
                catch(Exception ex)
                {
                    return new ObjectResult(new
                    {
                        status = false,
                        message = ex.Message,
                        inner = ex.InnerException?.Message
                    })
                    {
                        StatusCode = 500
                    };
                }
            }

            [HttpPost("BookFile")]
            [RoleAuthorize([1])]
            public async Task<IActionResult> UploadBookFile(IFormFile file)
            {
                try
                {
                    if (file == null || file.Length == 0)
                    {
                        return new BadRequestObjectResult(new
                        {
                            status = false,
                            message = "Файл не выбран"
                        });
                    }

                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "files", "books");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileExtension = Path.GetExtension(file.FileName);
                    var fileName = $"{Guid.NewGuid()}{fileExtension}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var relativePath = $"/files/books/{fileName}";

                    return new OkObjectResult(new
                    {
                        status = true,
                        fileUrl = relativePath
                    });
                }
                catch (Exception ex)
                {
                    return new ObjectResult(new
                    {
                        status = false,
                        message = ex.Message,
                        inner = ex.InnerException?.Message
                    })
                    {
                        StatusCode = 500
                    };
                }
            }
        }
    }
