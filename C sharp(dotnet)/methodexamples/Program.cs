User u1=new User("gudivada","AP",52000,6000);
u1.Name="Ravi 🙎🏻";
u1.Email="ravi@gmail.com";

Console.WriteLine($"Name : {u1.Name} , Email :{u1.Email}, Address:{u1.Address} , State:{u1.State} ");
u1.Password="admin@133";
Console.WriteLine("----------Updated password User Details");
Console.WriteLine($"Name : {u1.Name} , Email :{u1.Email}, Address:{u1.Address} , State:{u1.State} TotalSal: {u1.totalSalary}");
﻿// class Program
// {
//     static void Main(string[] args)
//     {
//         Console.WriteLine("THis is Main Method");
//         Main(10);
//         Main("HELLO",250);
//     }
//     static void Main(int a)
//     {
//         Console.WriteLine(a);
//     }
//     static void Main(string b, int a)
//     {
//         Console.WriteLine($"{a},{b}");
//     }
// }





// Student s1=new Student();

// Staff th1=new Staff(salary:95000,name:"sai");
// th1.display();


// Employee e1=new Employee(); 
// Console.WriteLine($"Name :{e1.name}, Email:{e1.email} ,Age: {e1.age}, phone:{e1.phoneNo}");


// Employee e2=new Employee(age:25, name:"ravi",email:"ravi@gmail.com",phoneNo:9874561230);


// Employee e3=new Employee(e2);

// Console.WriteLine($"Name :{e3.name}, Email:{e3.email} ,Age: {e3.age}, phone:{e3.phoneNo}");










void displayDetails(in string name, in int age)
{

    Console.WriteLine(name);
    Console.WriteLine(age);
}

string n = "sai";
int a = 26;
displayDetails(in n, in a);

// named arguments
void displayEmpDetails(string name, string email, int age)
{
    Console.WriteLine($"Name : {name} Email :{email} Age:{age}");
}
displayEmpDetails(age: 25, email: "sai@gmail.com", name: "sai kumar");
displayEmpDetails(email: "ravi@gmail.com", age: 35, name: "Ravi kumar");




void Sum(out int sum, params int[] arr)
{
    sum = 0;
    foreach (int a in arr)
    {
        sum += a;
    }

}
Sum(out int t1, 50, 'c');
Sum(out int t2, 10, 80, 30);
Sum(out int t3, 50, 60, 70, 90, 10);
Console.WriteLine(t1);
Console.WriteLine(t2);
Console.WriteLine(t3);



//optional parameters 
void Greet(string name = "Guest")
{
    Console.WriteLine($"Welcome {name}");
}
Greet();
Greet("Ravi Kumar");




Details d1 = new Details();
Console.WriteLine(d1.getName());


//overloading methods calling
MethodOverLoading.sendMsg();
MethodOverLoading.sendMsg(9872, "sai raj kumar");
MethodOverLoading.sendMsg(9872, "sai raj kumar");





Child c1 = new Child();
c1.Display();


//Implicit TypeCasting 
byte b = 24;
int i = b;
char ch = 'A';
int ai = ch;

Parent p1 = new Child();
// p1.testMethod();  not possible 


//down casting
Child c3=(Child) p1;
c3.testMethod();
c3.Display();
c3.getStdDetails();

//
Child c4=new Child();



double d = 98.5;
int dNum = (int)d;
char ch1=(char)dNum;
Console.WriteLine($"Max  Value : {int.MaxValue}");
Console.WriteLine($"Char ch1  Value : {ch1}");
Console.WriteLine($"Double Value : {d}");
Console.WriteLine($"Double to Int value: {dNum}");


Console.WriteLine(i);
Console.WriteLine(ai);
Console.WriteLine($"Size of the Int Memory : {sizeof(int)}");
Console.WriteLine($"Size of the byte Memory : {sizeof(byte)}");
Console.WriteLine($"Size of the Char Memory : {sizeof(char)}");


class Details
{
    internal string getName()
    {
        return "vivek ayan";
    }
}


class MethodOverLoading
{
    internal static void sendMsg()
    {
        Console.WriteLine("User Sending msg.....");
    }
    internal static int sendMsg(string address, int num)
    {
        Console.WriteLine("user Sending number Msg");
        return num;
    }
    public static void sendMsg(int num, string name)
    {
        Console.WriteLine($"user Sending both number:{num} and name:{name} in Msg");
    }
}