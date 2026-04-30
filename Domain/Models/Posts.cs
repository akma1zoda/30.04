using System;

namespace Domain.Models;

public class Posts
{
    public int PostId { get; set; }
    public int UserID { get; set; }
    public string Content { get; set; }
    public DateOnly CreationDate { get; set; }
    public int LikesCount { get; set; }
}
