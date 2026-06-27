using System.ComponentModel.DataAnnotations;

namespace BookApi.Requests
{
    public class UpdateBook
    {
        [Required(ErrorMessage = "Id книгаа обязателен")]
        public int id_Book { get; set; }
        [Required(ErrorMessage = "Название книгаа обязательно")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Описание книгаа обязательно")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Id жанра обязателен")]
        public int id_Genre { get; set; }
        [Required(ErrorMessage = "Дата создания книгаа обязательна")]
        public DateOnly Date { get; set; }
        public double Rating { get; set; }
        public string? img { get; set; }
        public string? fileUrl { get; set; }
        public string? Author { get; set; }
    }
}
