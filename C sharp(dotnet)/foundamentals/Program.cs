﻿// 
// 
// Employee.display();
// 
// string sentence="""{"name":"ravi","age":20}""";
// Console.WriteLine(sentence);
// 
// class Demo
// {
//    public void display()
//     {
//         Console.WriteLine("Demo Class");
//     }
// }

// 
// using System.Speech.Synthesis;
// 
// SpeechSynthesizer s = new SpeechSynthesizer();
// s.Speak("Hello, welcome to Dot Net Full Stack Development.");
// 
// 


//static Variable
using StaticVariables;
StaticVariables.Tea.orderTea();
new ConditionalStatements.AgeValidation().checkAge(50);
new ConditionalStatements.Course().display(25.2);
Console.WriteLine($"DayName of the 4 : {new ConditionalStatements.Day().displayDayName(4)}");

ConditionalStatements.Day.DisplayGrade();
ConditionalStatements.Skills.displaySkills();
ConditionalStatements.Skills.jumpingStatement();




MethodsExample.Display.getDetails();



//parameters and arguments
static void testMethod(string n, int m)
{
    Console.WriteLine($"M value :{m} , N Value{n}");
}
testMethod("ravi", 25);


//Pass by Value 
void Update(int number)
{
    Console.WriteLine(number);
}

int a = 10;
Update(a);


//ref parameter

void refMethod(Course cref)
{
    Console.WriteLine(cref);
}

Course c1 = new Course();
refMethod(c1);



void Calculate(int a, int b , out int sum, out int product)
{   
    sum=a+b;
    product=a*b;
}

Calculate(10,20, out int s, out int p);
Console.WriteLine(s);
Console.WriteLine(p);



class Course
{

}


namespace MethodsExample
{
    class Display
    {
        static string[] stdDetails;
        public static void getDetails()
        {
            stdDetails = ["name:ravi", "rollNo:SRGEC2026"];
            Console.WriteLine(stdDetails[0] + " " + stdDetails[1]);
        }
    }
}







namespace ConditionalStatements
{
    //forEach 
    class Skills
    {

        public static void jumpingStatement()
        {
            for (int i = 0; i <= 10; i++)
            {
                if (i == 5)
                {
                    break;
                }
                if (i == 3)
                {
                    continue;
                }

                Console.WriteLine(i);
            }
        }


        public static void displaySkills()
        {

            Skills str1 = new Skills();
            Skills str2 = new Skills();
            Console.WriteLine($"*****{str1 == str2}*********");
            Console.WriteLine(str1.Equals(str2));
            Console.WriteLine(Skills.ReferenceEquals(str1, str2));



            string[] skills = ["Html", "CSS", "JS", "Angular ", ".net", "ASP .NET"];

            foreach (string skill in skills)
            {
                Console.WriteLine(skill);
            }

            string str = "java";

            foreach (char ch in str)
            {
                Console.WriteLine(ch);
            }
        }

    }




    //switch Expression 
    class Day
    {

        public static void DisplayGrade()
        {

            int marks = 45;

            string gradeResult = marks switch
            {
                <= 0 or >= 100 => "Invalid Marks",
                >= 90 => "S grade",
                >= 80 => "A grade",
                >= 70 => "B grade",
                >= 60 => "C grade",
                >= 50 => "D grade",
                >= 40 => "E grade",

                _ => "Fail"
            };
            Console.WriteLine(gradeResult);
        }

        public string displayDayName(int dayNo)
        {
            string name = dayNo switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Wednesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Invalid Day"
            };

            return name;
        }
    }


    class Course
    {
        public void display(double no)
        {
            switch (no)
            {
                case 20.2:
                    {
                        Console.WriteLine($"Case 1: {no}");

                    }
                    break;
                case 25.2:
                    {

                        Console.WriteLine($"Case 2: {no}");
                    }
                    break;

                default:
                    {

                        Console.WriteLine("default Statement");
                    }
                    break;
            }
        }
    }


    class AgeValidation
    {
        public void checkAge(int age)
        {
            if (age > 18 && age < 25)
            {
                Console.WriteLine("user age between 18 to 25");
            }
            else if (age > 25 && age < 35)
            {
                Console.WriteLine("user age between 25 to 35");
            }
            else
            {
                Console.WriteLine("Minor");
            }
        }
    }
}



namespace StaticVariables
{
    class Tea
    {
        static int orderCount;
        static int price = 15;
        static bool isOrdered;
        static int b;


        public static void orderTea()
        {

            int a = 10;
            a = 20;
            Console.Write(a);
            orderCount = 150;

            Console.WriteLine($"Is User Ordered{orderCount}");
            Console.WriteLine($"order Count : {orderCount}");
            Console.WriteLine($"Total Price : {orderCount * price}");
        }
    }
}