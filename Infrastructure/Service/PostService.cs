using System;
using System.Security.Cryptography.X509Certificates;
using Dapper;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Service;


public class PostService
{
    private readonly Connection text = new();
    public List<Posts> GetAllPosts()
    {
        using var connection = text.ConnectionText();
        connection.Open();
        var sql = "select * from Posts";
        return connection.Query<Posts>(sql).ToList();
    }

    public void AddPosts(Posts Posts)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        if (string.IsNullOrWhiteSpace(Posts.Content))
        {
            System.Console.WriteLine("Content is requared!");
            return;
        }
    
        var sql = @"insert into Posts(Postsid,userid,content,creationdate,Likescount)
        values(@Postsid,@userid,@content,@creationdate,@Likescount)";
        var res = connection.Execute(sql, Posts);
        if (res == 0)
        {
            System.Console.WriteLine("Failed to add");
            return;
        }
        System.Console.WriteLine("Added successfully");
    }
    public Posts? GetPostsById(int id)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        var sql = @"select * from Posts where Postsid = @postsid";
        return connection.QueryFirstOrDefault<Posts>(sql, new { id });
    }
    public void UpdatePosts(Posts Posts)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        if (string.IsNullOrWhiteSpace(Posts.Content))
        {
            System.Console.WriteLine("Content is requared!");
            return;
        }
       
        var sql = @"update Posts set userid=@userid,content=@content,creationdate=@creationdate, likescount=@likescount where Postsid=@Postsid";
        var res = connection.Execute(sql, Posts);
        if (res == 0)
        {
            System.Console.WriteLine("Failed to Update");
            return;
        }
        System.Console.WriteLine("Updated successfully");
    }

    public void DeletePosts(int id)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        var check2 = "select * from Posts where Postid = @id";
        var exists2 = connection.QueryFirstOrDefault(check2, new { id });
        if (exists2 == null)
        {
            System.Console.WriteLine("Id not founded ");
            return;
        }
        var sql = @"delete from Posts where Postsid = @id";
        var res = connection.Execute(sql, new { id });
    }

}


