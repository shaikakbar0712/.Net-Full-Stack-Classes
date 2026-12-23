class Employee
{
    public int salary = 10;
    public string role = "developer";
    static int? a;
    public static void display()
    {


        a = 10;
        Console.WriteLine(a);
        Employee e1 = new Employee();
        e1.salary = 10000;
        e1.role = "Developer";

        Employee e2 = new Employee();
        e2.salary = 50000;
        e2.role = "AI Engineer";

        Console.WriteLine($"salary : {e1.salary} Role :{e1.role}");

        Console.WriteLine("salary :" + e2.salary + " Role :" + e2.role);


        // local variables
        // string name = "ravi";
        // int age = 25;
        // Console.WriteLine("Emp Name : " + name);
        // Console.WriteLine("Emp Age : " + age);
    }

}