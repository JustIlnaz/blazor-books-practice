using System.ComponentModel.DataAnnotations;

namespace BookApi.Requests
{
    public class CreateGenre
    {
        [Required(ErrorMessage = "Название жанра обязательно")]
        public string Name { get; set; }
    }
}
