using System;

namespace Domain.Models;

public class Likes
{
    public int LikeId { get; set; }
    public int UserId { get; set; }
    public int PostId { get; set; }
    public DateOnly LikeDate { get; set; }
}
