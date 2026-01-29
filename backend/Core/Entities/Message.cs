namespace backend.Core.Entities
{
    public class Message : BaseEntity<long>
    {
        public string SenderUsername { get; set; }
        public string ReceiverUsername { get; set; }
        public string Text { get; set; }
    }
}
