using System;
using Domain.Models;
using Infrastructure.Service;

var user = new UserService();
/////1 Get
// foreach (var item in user.GetAllUsers())
// {
//     System.Console.WriteLine($"{item.UserId} | {item.UserName} | {item.Email} | {item.FullName} | {item.RegistrationDate}");
// }
//// 2 Add
// var user1 = new User
// {
//     UserId = 11,
//     UserName = "akma1zoda",
//     Email = "ardasher@gmail.com",
//     FullName = "Akmalzoda Ardasher",
// };
// user.AddUser(user1);
//3 GetById
// var a = user.GetUserById(11);
// System.Console.WriteLine($"{a.UserId} | {a.UserName} | {a.Email} | {a.RegistrationDate}");

//4Delete
// user.DeleteUser(10);

//5
// var user2 = new User
// {
//     UserId = 10,
//     UserName = "Yahyo",
//     Email = "yahyo@gmail.com",
//     FullName = "Murodov Yahyo"
// };
// user.UpdateUser(user2);