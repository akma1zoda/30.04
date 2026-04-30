using System;
using System.Security.Cryptography.X509Certificates;
using Dapper;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Service;

public class CommentService
{
    private readonly Connection text = new();

    public void AddComment(Comments comment)
    {
        using var connection = text.ConnectionText();
        connection.Open();

        if (string.IsNullOrEmpty(comment.Content))
        {
            System.Console.WriteLine("Content is required.");
            return;
        }

        var sql = @$"insert into comments (content, userid, postid, creationdate) 
            values ('{comment.Content}', {comment.UserId}, {comment.PostId}, '{comment.CreationDate:yyyy-MM-dd}');";
        connection.Execute(sql, comment);
        System.Console.WriteLine($"Comment by User {comment.UserId} on Post {comment.PostId} added successfully!");
    }
    public void GetAllComments()
    {
        using var connection = text.ConnectionText();
        connection.Open();

        var sql = "select commentid, userid, postid, content, creationdate::text from comments";
        var comments = connection.Query<Comments>(sql);

        foreach (var comment in comments)
        {
            System.Console.WriteLine($"CommentId: {comment.CommentId}, UserId: {comment.UserId}, PostId: {comment.PostId}, Content: {comment.Content}, CreationDate: {comment.CreationDate:yyyy-MM-dd}");
        }
    }
    public void GetCommentById(int commentId)
    {
        using var connection = text.ConnectionText();
        connection.Open();

        var sql = $"select commentid, userid, postid, content, creationdate::text from comments where commentid ";
        var comment = connection.QueryFirstOrDefault<Comments>(sql, commentId);

        if (comment != null)
        {
            System.Console.WriteLine($"CommentId: {comment.CommentId}, UserId: {comment.UserId}, PostId: {comment.PostId}, Content: {comment.Content}, CreationDate: {comment.CreationDate:yyyy-MM-dd}");
        }
        else
        {
            System.Console.WriteLine($"Comment with Id not found.");
        }
    }
}