// 
using System.Net.Sockets;
// tuples 
// var student=(100,"akbar",90);
// Console.WriteLine(student);
// //named tuples
// var cDetails=(id:100,name:"Akbar",address:"Podili");
// Console.WriteLine(cDetails);
// cDetails.id=250;
// Console.WriteLine(cDetails);
// Console.WriteLine(cDetails.id);
// Console.WriteLine(cDetails.name);
// Console.WriteLine(cDetails.address);

// // tuple returning multiple types
// (int,int,string,bool) Calculate(int a, int b)
// {
//     int sum = a+b;
//     int product=a*b;
//     string sent="Result";
//     bool value=true;

//     return (sum,product,sent,value);
// }
// Console.WriteLine(Calculate(34,52));

//Exception handling

// try
// {
//     Console.WriteLine("Enter Any Number: ");
//     int.TryParse(Console.ReadLine(), out int number);
//     int num=10/number;
//     Console.WriteLine(num);

// }
// catch(DivideByZeroException e)
// {
//     Console.WriteLine($"Handled:{e.StackTrace}");
// }