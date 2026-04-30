using System;
using System.Security.Cryptography.X509Certificates;
using Dapper;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Service;

public class UserService
{
    private readonly Connection text = new();
    public List<User> GetAllUsers()
    {
        using var connection = text.ConnectionText();
        connection.Open();
        var sql = "select * from users";
        return connection.Query<User>(sql).ToList();
    }

    public void AddUser(User user)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        if (string.IsNullOrWhiteSpace(user.UserName))
        {
            System.Console.WriteLine("UserName is requared!");
            return;
        }
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            System.Console.WriteLine("Email is requared!");
            return;
        }
        if (string.IsNullOrWhiteSpace(user.FullName))
        {
            System.Console.WriteLine("FullName is requared!");
            return;
        }
        var check = "select * from users where username = @username";
        var exists = connection.QueryFirstOrDefault(check, new { user.UserName });
        if (exists != null)
        {
            System.Console.WriteLine("Username already exits");
            return;
        }
        var check2 = "select * from users where email = @email";
        var exists2 = connection.QueryFirstOrDefault(check2, new { user.Email });
        if (exists2 != null)
        {
            System.Console.WriteLine("Email already exits");
            return;
        }
        var sql = @"insert into users(userid,username,email,fullname,registrationdate)
        values(@userid,@username,@email,@fullname,@registrationdate)";
        var res = connection.Execute(sql, user);
        if (res == 0)
        {
            System.Console.WriteLine("Failed to add");
            return;
        }
        System.Console.WriteLine("Added successfully");
    }
    public User? GetUserById(int id)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        var sql = @"select * from users where userid = @id";
        return connection.QueryFirstOrDefault<User>(sql, new { id });
    }
    public void UpdateUser(User user)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        if (string.IsNullOrWhiteSpace(user.UserName))
        {
            System.Console.WriteLine("UserName is requared!");
            return;
        }
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            System.Console.WriteLine("Email is requared!");
            return;
        }
        if (string.IsNullOrWhiteSpace(user.FullName))
        {
            System.Console.WriteLine("FullName is requared!");
            return;
        }
        var check = "select * from users where username = @username";
        var exists = connection.QueryFirstOrDefault(check, new { user.UserName });
        if (exists != null)
        {
            System.Console.WriteLine("Username already exits");
            return;
        }
        var check2 = "select * from users where email = @email";
        var exists2 = connection.QueryFirstOrDefault(check2, new { user.Email });
        if (exists2 != null)
        {
            System.Console.WriteLine("Email already exits");
            return;
        }
        var sql = @"update users set UserName=@username, email=@email, fullname=@fullname,registrationdate=@registrationdate where userid=@userid";
        var res = connection.Execute(sql, user);
        if (res == 0)
        {
            System.Console.WriteLine("Failed to Update");
            return;
        }
        System.Console.WriteLine("Updated successfully");
    }

    public void DeleteUser(int id)
    {
        using var connection = text.ConnectionText();
        connection.Open();
        var check2 = "select * from users where userid = @id";
        var exists2 = connection.QueryFirstOrDefault(check2, new { id });
        if (exists2 == null)
        {
            System.Console.WriteLine("Id not founded ");
            return;
        }
        var sql = @"delete from users where userid = @id";
        var res = connection.Execute(sql, new { id });
    }

}
