﻿using System.Collections.Generic;
using System.Security.Cryptography;

ProgramClass o1=new ProgramClass();
o1.order();



//Predicate 

// Predicate<int> isEligible = (age) => age >= 18;

// Console.WriteLine(isEligible(15));
// Console.WriteLine(isEligible(25));


// HashSet<int> b1 = new() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
// b1.RemoveWhere(x => x >= 2 && x <= 7);
// foreach (var item in b1)
// {
//     Console.Write(item + " ");
// }

// Console.WriteLine("\n");

// List<int> nos = new() { 1, 2, 3, 4, 5, 6, 7, 85, 21, 55, 22, 65 };
// List<int> evenList = nos.FindAll((x) => x % 2 == 0);


// // Expression Lambda
// Func<int, int, int> add = (a, b) => a + b;
// Console.WriteLine("\n" + add(10, 20));

// //Statement lambda 
// Action<string, int> person = (name, age) =>
// {
//     Console.WriteLine("Welcome");
//     Console.WriteLine(name);
//     Console.WriteLine(age);
// };

// person("reddy", 25);


// Laptop l1 = new Laptop();
// l1.Notify();


// MainClass m1 = new MainClass();
// m1.performOperation();

// ArrayList<string> al1 = new ArrayList<string>();
// al1.push("html");
// al1.push("CSS");
// al1.push("JS");
// al1.push("SQL");
// al1.push("node js");
// Console.WriteLine("\n");
// al1.display();
// Console.WriteLine("\n");

// al1.displayValue<string>("HELLO");
// al1.displayValue<int>(100);
// al1.displayValue<bool>(true);


// ArrayList<int> al2 = new ArrayList<int>();



// 
// StackExample sa=new StackExample();
// sa.display();
// 
// QueueExample qe=new QueueExample();
// qe.display();
// 
// 
// 
// HashSet<int> a = new() { 10, 20, 30 };
// HashSet<int> b = new() { 30, 40, 50 };
// 
// Console.WriteLine("-----------UnionWith--------------");
// a.UnionWith(b); //add all elements b->a 
// foreach (int e in a)
// {
//     Console.Write($"{e} "); //10,20,30,40,50
// }
// Console.WriteLine("\n");
// 
// Console.WriteLine("-----------IntersectWith--------------");
// a.IntersectWith(b);
// foreach (int e in a)
// {
//     Console.Write($"{e} ");
// }
// 
// 
// 
// // Console.WriteLine(a);
// 
// Console.WriteLine("\n");
// 
// 
// HashSetExample s1 = new HashSetExample();
// s1.display();
// 
// 
// User u1 = new User(101, "teja", "teja@gmail.com", 9874561230, "vijayawada");
// User u2 = new User(102, "hrushi", "hrushi@gmail.com", 987485421, "bangalore");
// User u3 = new User(103, "sai harsha", "saiharsha@gmail.com", 987456414, "kochi");
// 
// Orders o1 = new Orders(1001, 101, "shopped", "15.12.2026");
// Orders o2 = new Orders(1002, 101, "delivered", "15.2.2025");
// Orders o3 = new Orders(1001, 102, "shopped", "25.12.2026");
// 
// Dictionary<Orders, User> details = new();
// details.Add(o1, u1);
// details.TryAdd(o2, u1);
// details.Add(o3, u2);
// 
// Console.WriteLine(details[o1]);
// Console.WriteLine(details[o2]);
// Console.WriteLine(details[o3]);
// 
// Console.WriteLine("-------------------------");
// foreach (var userOrderDetails in details)
// {
//     Console.WriteLine($"{userOrderDetails.Key} , {userOrderDetails.Value}");
// }
// 
// 
// 
// 
// DictionaryExample d1 = new DictionaryExample();
// d1.display();
// 
// ListExample le = new ListExample();
// le.displayList();
// 
// 
// MovieDetails m1 = new MovieDetails("reality", 250, "25-12-2026");
// MovieDetails m2 = new MovieDetails("RRR", 550, "25-12-2024");
// MovieDetails m3 = new MovieDetails("bahubali", 450, "25-12-2022");
// MovieDetails m4 = new MovieDetails("pusha", 250, "25-12-2026");
// MovieDetails m5 = new MovieDetails("pusha-2", 250, "26-2-2025");
// MovieDetails m6 = new MovieDetails("pusha-3", 250, "28-04-2026");
// 
// 
// List<MovieDetails> movieList = new();
// movieList.Add(m1);
// movieList.Add(m2);
// movieList.Add(m3);
// movieList.Add(m4);
// movieList.Add(m5);
// movieList.Add(m6);
// 
// foreach (MovieDetails movie in movieList)
// {
//     Console.WriteLine($"Name : {movie.name}, Price: {movie.price}, ReleaseDate: {movie.releaseDate}");
// }
// 
// record MovieDetails(string name, double price, string releaseDate);