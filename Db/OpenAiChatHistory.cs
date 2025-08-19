using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BrokerMetrics.Gpt.Api.Db
{
    [Table("chat_history", Schema = "vsanchez")]
    public class OpenAiChatHistory
    {
        [Column(name:"id")]
        [Key]
        public Guid Id { get; set; }
        [Column(TypeName = "json")]
        public string? MessageList   { get; set; }
        [Column(name:"created_timestamp")]
        public DateTime CreatedTimestamp { get; set; }
    }
}
