using System;
using System.Security.Cryptography.X509Certificates;
using Dapper;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Service;

public class MainService
{
    private readonly Connection text = new();
    public List<User> GetUsersOrderByRegistration()
    {
        using var connection = text.ConnectionText();
        connection.Open();

        var sql = @"Select * from users
        order by registration_date asc";

        return connection.Query<User>(sql).ToList();
    }

    public int GetLikeCountByPost(int postId)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        var sql = @"select count(*)
                    from likes
                    where post_id = @PostId";
        return connection.ExecuteScalar<int>(sql, new { PostId = postId });
    }

}
