using BookApi.DatabaseContext;
using BookApi.Interfaces;
using BookApi.Models;
using BookApi.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Services
{
    public class BookServices : IBookServices
    {

        private readonly ContextDb _contextDb;
        public BookServices(ContextDb contextDb)
        {
            _contextDb = contextDb;
        }
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _contextDb.Books.Include(x => x.Genre).ToListAsync();
            
            if(books == null)
            {
                return new NotFoundObjectResult(new
                {
                    error = "Книги не найдены"
                });
            }

            return new OkObjectResult(new
            {
                status = true,
                books
            });

        }

        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _contextDb.Books.Include(x => x.Genre).FirstOrDefaultAsync(x => x.id_Book == id);

            if (book == null)
            {
                return new NotFoundObjectResult(new
                {
                    error = "Книга не найден"
                });
            }

            return new OkObjectResult(new
            {
                status = true,
                book
            });
        }

        public async Task<IActionResult> CreateBook(CreateBook newBook)
        {
            var book = new Books()
            {
                name = newBook.Name,
                description = newBook.Description,
                id_Genre = newBook.id_Genre,
                date = newBook.Date,
                rating = newBook.Rating,
                img = newBook.img,
                fileUrl = newBook.fileUrl,
                author = newBook.Author
            };

            

            await _contextDb.Books.AddAsync(book);
            await _contextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                book
            });
        }

        public async Task<IActionResult> UpdateBook(UpdateBook updateBook)
        {
            var book = await _contextDb.Books.Include(x => x.Genre).FirstOrDefaultAsync(x => x.id_Book == updateBook.id_Book);

            if (book == null)
            {
                return new NotFoundObjectResult(new
                {
                    error = "Книга не найден"
                });
            }

            book.name = updateBook.Name;
            book.description = updateBook.Description;
            book.date = updateBook.Date;
            book.rating = updateBook.Rating;
            book.id_Genre = updateBook.id_Genre;
            book.img = updateBook.img;
            book.fileUrl = updateBook.fileUrl;
            book.author = updateBook.Author;

            await _contextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                book
            });
        }

        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _contextDb.Books.Include(x => x.Genre).FirstOrDefaultAsync(x => x.id_Book == id);

            if( book == null)
            {
                return new NotFoundObjectResult(new
                {
                    error = "Книга не найден"
                });
            }

            _contextDb.Remove(book);
            await _contextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                book
            });
        }

        public async Task<IActionResult> GetAllGenre()
        {
            var genres = await _contextDb.Genres.ToListAsync();

            if(genres == null)
            {
                return new NotFoundObjectResult(new
                {
                    status = false,
                    message = "Жанры не найдены"
                });
            }

            return new OkObjectResult(new
            {
                status = true,
                genres
            });
        }

        public async Task<IActionResult> CreateGenre(CreateGenre newGenre)
        {
            var genre = new Genre()
            {
                name = newGenre.Name
            };

            await _contextDb.Genres.AddAsync(genre);
            await _contextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true,
                genre
            });
        }
    }
}
