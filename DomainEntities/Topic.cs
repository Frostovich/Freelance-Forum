using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace forum.DomainEntities;
[Table("topic")]
public class Topic
{
    [Key]
    [Column("topic_id")]
    public int Topicid { get; set; }

    [Column("topic_title")]
    public string TopicTitle { get; set; }
    [Column("topic_content")]
    public string TopicContent { get; set; }
    [Column("created_at")]
    public DateTime CreatedOn { get; set; }
    [ForeignKey("UserID")]
    public int UserID { get; set; }
    public User user { get; set; }
    
    public ICollection<Messages> MessagesOfTopics { get; set; }
}