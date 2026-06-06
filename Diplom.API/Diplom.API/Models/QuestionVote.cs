using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diplom.API.Models;

[Table("QuestionVotes")]
public class QuestionVote
{
    [Key]
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public int UserId { get; set; }
    public int Value { get; set; }
}