// namespace ConditionalStatements
// {
//     class AgeValidation
//     {
//         void checkAge(int age)
//         {
//             if (age > 18 && age < 25)
//             {
//                 Console.WriteLine("User age b/w 18 to 25");
//             }
//             else if (age>25 && age<45)
//             {
//                 Console.WriteLine("User age b/w 25 to 45");

//             }
//             else
//             {

//                 Console.WriteLine("Minor");
//             }
//         }
//     }
//

// using System.Speech.Synthesis;

// int x=10;
// x=25;
// SpeechSynthesizer synth = new SpeechSynthesizer();
// synth.Speak("Hello, welcome to the world of C# programming!");
// Employee e1=new Employee();
// string name="""
// abdul
// rahman
// """;
// Console.WriteLine(name);
// Employee.Display();
// class Datatypes
// {
//     static void displayAllTypes()
//     {
// int a=10;
// byte b=10;
// Console.WriteLine(a);
// Console.WriteLine(b);

//     }
// }

// Console.WriteLine($"Day is:{new ConditionalStatements.Day().displayDay(5)}");
// Console.WriteLine($"Grade is:{new ConditionalStatements.Day().displayGrades(67)}");
// ConditionalStatements.Skills.
// namespace ConditionalStatements
// {
// class Day
// {
// public string displayDay(int dayno)
// {string name=dayno switch
// {
//     1=>"Monday",
//     2=>"Tuesday",
//     3=>"Wednesday",
//     4=>"Thursday",
//     5=>"Friday",
//     6=>"Saturday",
//     7=>"Sunday",
//     _=>"Invalid Day"
// };
// return name;
// }
// }
// class Skills
//         {
//             void displaySkills()
//             {
//                 Skills str1=new Skills();
//                 Skills str2=new Skills();
//                 Console.WriteLine($"****{str1==str2}*******");
//                 Console.WriteLine(str1.Equals(str2));
//                 Console.WriteLine(Skills.ReferenceEquals(str1,str2));

//                 string[] skills=["Html","CSS","JS","Angular",".net"];
//                 Console.WriteLine(skills[1]);
//                 foreach (string skill in skills)
//                 {

//                 }
//             }

//         }
// public char displayGrades(int marks)
// {
//     char grade=marks switch
//     {
//         >=90=>'A',
//         >=80=>'B',
//         >=70=>'C',
//         >=60=>'D',
//         >=50=>'E',
//         _=>'F'
//     };
//     return grade;
// }

// }
// MethodsExample.Display.getDetails();
// parameters and Arguments
// static void testMethod(string n,int m)
// {
//     Console.WriteLine($"M value:{m}, N value:{n}");
// } 
// testMethod("Akbar",21);
//pass by Value
// void Update(int number)
// {
//     Console.WriteLine(number);
// }
// int a=10;
// Update(a);

//ref Parameter
// void Refmethod(Course cref)
// {
//  Console.WriteLine(cref);   
// }
// Course c1=new Course();
// Refmethod(c1);
// class Course
// {
    
// }
//out variable
// int.TryParse(Console.ReadLine(out string x))


// void Calculate(int a, int b, out int sum, out int product)
// {
//     sum = a + b;
//     product = a * b;
// }
// Calculate(10, 20, out int s, out int p);
// namespace MethodsExample
// {
//     class Display
//     {
//             static string[] stdDetails;
//         public static void getDetails()
//         {
//            stdDetails=["name:Akbar","roll:12Q0"];
//            Console.WriteLine(stdDetails[0]+" "+stdDetails[1]);

//         }
//     }
// }