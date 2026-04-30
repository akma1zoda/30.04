using System;
using Dapper;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Service;

public class LikeService
{
    private readonly Connection text = new();
    public void AddLike(Likes like)
    {
        using var connection = text.ConnectionText();
        connection.Open();

        var sql = @$"insert into likes (userid, postid, likedate) 
            values ({like.UserId}, {like.PostId}, '{like.LikeDate:yyyy-MM-dd}');";
        connection.Execute(sql, like);
        System.Console.WriteLine($"Like by User {like.UserId} on Post {like.PostId} added successfully!");
    }
    public void GetAllLikes()
    {
        using var connection = text.ConnectionText();
        connection.Open();

        var sql = "select likeid, userid, postid, likedate::text from likes";
        var likes = connection.Query<Likes>(sql);

        foreach (var like in likes)
        {
            System.Console.WriteLine($"LikeId: {like.LikeId}, UserId: {like.UserId}, PostId: {like.PostId}, LikeDate: {like.LikeDate:yyyy-MM-dd}");
        }
    }
    public void DeleteLike(int likeId)
    {
        using var connection = text.ConnectionText();
        connection.Open();

        var sql = $"delete from likes where likeid";
        connection.Execute(sql, new { likeId });
        System.Console.WriteLine($"Like with Id deleted successfully!");
    }
}
