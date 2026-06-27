namespace BookClient.ApiRequests.Model
{
    public class MessageModel
    {
        public int id_Message { get; set; }
        public int bookId { get; set; }
        public int userId { get; set; }
        public string? text { get; set; }
        public string? imageUrl { get; set; }
        public DateTime createdAt { get; set; }
        public bool isEdited { get; set; }
    }
}
