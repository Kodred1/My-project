using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diplom.API.Models;

[Table("Questions")]
public class Question
{
    [Key]
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? AnswerText { get; set; }
    public DateTime? AnswerDate { get; set; }
    public int Likes { get; set; }
    public int Dislikes { get; set; }

    [NotMapped]
    public int UserVote { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }

    [ForeignKey("UserId")]
    public virtual User? User { get; set; }
}