// interface Demo
// {
//     void testMethod();
// }
// interface University
// {
//    public static string uName;
//    public static string address;
// }
// class College: University, Demo
// {
//    public static string uName;
//    public static string address;
//     static College()
//     {
//         uName="Akbar";
//         address="Gudivada";
//     }
//     public void testMethod()
//     {
//         Console.WriteLine("This is Test Method");
//     }
// }

// class Details : College
// {

// }

abstract class Person
{
    public string name;
    public string email;
    public int age;
    public  abstract void displayDetails();
}

class Student : Person
{
    public Student(string name, string email, int age)
    {  
        this.name = name;
        this.email = email;
        this.age = age;
    }
    public override void displayDetails()
    {   
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Email: " + email);
        Console.WriteLine("Age: " + age);
        study();
        writeExam();
    }

    public void study()
    {
        Console.WriteLine($"{name} Studying for the exams...");
    }

    public void writeExam()
    {
        Console.WriteLine($"{name} Writing the exam...");
    }
}


class Staff : Person
{
    public Staff(string name, string email, int age)
    {
        this.name = name;
        this.email = email;
        this.age = age;
    }
    public override void displayDetails()
    {   
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Email: " + email);
        Console.WriteLine("Age: " + age);
        teach();
        Evaluate();
    }

    public void teach()
    {
        Console.WriteLine($"{name} Teaching the students...");
    }

    public void Evaluate()
    {
        Console.WriteLine($"{name} Evaluating the students...");
    }
}

class Principal : Person
{
    public Principal(string name, string email, int age)
    {
        this.name = name;
        this.email = email;
        this.age = age;
    }
    public override void displayDetails()
    {   
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Email: " + email);
        Console.WriteLine("Age: " + age);
        manageCollege();
        
    }

   
    public void manageCollege()
    {
        Console.WriteLine($"{name} Managing the college...");
    }
}

// class Person
// {
//     public string name;
//     // public string Name
//     // {
//     //     get
//     //     {
//     //         return name;
//     //     }
//     // }
//     public string email;
//     public int age;

//     public Person(string name, string email, int age)
//     {
//         this.name = name;
//         this.email = email;
//         this.age = age;
//     }

//     public void DisplayDetails()
//     {
//         Console.WriteLine($"Name:{name},Email:{email},Age:{age}");
//     }
// }

// class Student:Person
// {

//     public Student(string? name,string? email,int age):base(name, email, age)
//     {
        
//     }
//     public void Study()
//     {
//         Console.WriteLine($"{name} studying for the exam");
   
//     }
//     public void writeExam()
//     {
//         Console.WriteLine($"{name} writes the exam");
//     }
// }

// class Staff:Person
// {
//     public Staff(string? name,string? email,int age):base(name, email, age)
//     {
        
//     }

//     public void teach()
//     {
//         Console.WriteLine($"{name} is teaching Dotnet");
   
//     }
//     public void evaluate()
//     {
//         Console.WriteLine($"{name} is evaluates the student performance");
//     }
// }

// class Principle:Person
// {
//     public Principle(string? name,string? email,int age):base(name, email, age)
//     {
        
//     }

//     public void manageCollege()
//     {
//         Console.WriteLine($"{name} manages the College");
   
//     }
// }