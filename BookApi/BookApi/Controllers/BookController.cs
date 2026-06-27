using BookApi.CustomAtributes;
using BookApi.DatabaseContext;
using BookApi.Interfaces;
using BookApi.Requests;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [ApiController]
    
    public class BookController : Controller
    {
        private readonly IBookServices _bookServices;

        public BookController(IBookServices bookServices)
        {
            _bookServices = bookServices;
        }

        [HttpGet]
        [Route("GetAllBooks")]
        [RoleAuthorize([1,2])]  
        public async Task<IActionResult> GetAllBooks()
        {
            return await _bookServices.GetAllBooks();
        }

        [HttpGet]
        [Route("GetBookById")]
        [RoleAuthorize([1,2])]
        public async Task<IActionResult> GetBookById(int id)
        {
            return await _bookServices.GetBookById(id);
        }

        [HttpPost]
        [Route("CreateBook")]
        [RoleAuthorize([1])]
        public async Task<IActionResult> CreateBook([FromBody]CreateBook newBook)
        {
            return await _bookServices.CreateBook(newBook);
        }

        [HttpPut]
        [Route("UpdateBook")]
        [RoleAuthorize([1])]
        public async Task<IActionResult> UpdateBook([FromBody]UpdateBook updateBook)
        {
            return await _bookServices.UpdateBook(updateBook);
        }

        [HttpDelete]
        [Route("DeleteBook")]
        [RoleAuthorize([1])]
        public async Task<IActionResult> DeleteBook(int id)
        {
            return await _bookServices.DeleteBook(id);
        }
        [HttpGet]
        [Route("GetAllGenres")]
        [RoleAuthorize([1,2])]
        public async Task<IActionResult> GetAllGenres()
        {
            return await _bookServices.GetAllGenre();
        }

        [HttpPost]
        [Route("CreateGenre")]
        [RoleAuthorize([1])]
        public async Task<IActionResult> CreateGenre([FromBody] CreateGenre newGenre)
        {
            return await _bookServices.CreateGenre(newGenre);
        }
    }
}
