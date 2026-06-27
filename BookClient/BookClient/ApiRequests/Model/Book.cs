namespace BookClient.ApiRequests.Model
{
    public class GenreResponse
    {
        public int id_Genre { get; set; }
        public string name { get; set; }
    }
    public class BookResponse
    {
        public int id_Book { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int id_Genre { get; set; }
        public GenreResponse Genre { get; set; }
        public DateOnly date { get; set; }
        public double rating { get; set; }
        public string? img { get; set; }
        public string? fileUrl { get; set; }
        public string? author { get; set; }
    }

    public class BooksListResponse
    {
        public bool status { get; set; }
        public List<BookResponse> books { get; set; } 
    }
    public class GenresListResponse
    {
        public bool status { get; set; }
        public List<GenreResponse> genres { get; set; }
    }
    
    public class CreateBookResponse
    {
        public bool status { get; set; }
        public BookResponse book { get; set; }
    }

    public class GetBookByIdResponse
    {
        public bool status { get; set; }
        public BookResponse book { get; set; }
    }
    
    public class UpdateBookResponse
    {
        public bool status { get; set; }
        public BookResponse book { get; set; }
    }

    public class UploadImageResponse
    {
        public bool status { get; set; }
        public string? img { get; set; }
        public string? message { get; set; }
    }
    public class UploadBookFileResponse
    {
        public bool status { get; set; }
        public string? fileUrl { get; set; }
        public string? message { get; set; }
    }
    public class CreateBookRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int id_Genre { get; set; }
        public DateOnly Date { get; set; }
        public double Rating { get; set; }
        public string? img { get; set; }
        public string? fileUrl { get; set; }
        public string? Author { get; set; }
    }

    public class UpdateBookRequest
    {
        public int id_Book { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int id_Genre { get; set; }
        public DateOnly Date { get; set; }
        public double Rating { get; set; }
        public string? img { get; set; }
        public string? fileUrl { get; set; }
        public string? Author { get; set; }
    }

    public class CreateGenreRequest
    {
        public string Name { get; set; }
    }

    public class CreateGenreResponse
    {
        public bool status { get; set; }
        public GenreResponse genre { get; set; }
    }
}
