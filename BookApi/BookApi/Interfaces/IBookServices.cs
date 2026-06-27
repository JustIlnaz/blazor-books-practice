using BookApi.Requests;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Interfaces
{
    public interface IBookServices
    {
        Task<IActionResult> GetAllBooks();
        Task<IActionResult> GetBookById(int id);
        Task<IActionResult> CreateBook(CreateBook newBook);
        Task<IActionResult> UpdateBook(UpdateBook updateBook);
        Task<IActionResult> DeleteBook(int id);
        Task<IActionResult> GetAllGenre();
        Task<IActionResult> CreateGenre(CreateGenre newGenre);
    }
}
