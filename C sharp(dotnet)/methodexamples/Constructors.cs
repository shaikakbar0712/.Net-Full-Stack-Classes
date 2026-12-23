class Employee
{
    public string name;
    public int age;
    public long phoneNo;
    public string email;

    public static string address;


    public Employee()
    {
        name = "unknown";
        age = 0;
        phoneNo = 000000000000;
        email = "unknown@gmail.com";
    }


    //copying constructor
    public Employee(Employee e)
    {
        name = e.name;
        age = e.age;
        phoneNo = e.phoneNo;
        email = e.email;
    }

    public Employee(string name, int age, long phoneNo, string email)
    {
        this.name = name;
        this.age = age;
        this.phoneNo = phoneNo;
        this.email = email;
    }


    static Employee()
    {
        address = "bangalore";
        Console.WriteLine("This is Static Constructor");
        Console.WriteLine(address);
    }

}



///Constructor Chaining 
class Student
{
    public Student():this(100)
    {
        Console.WriteLine("Default Constructor..."); 
    }

    public Student(int id):this(200,"rani kumari")
    {
        Console.WriteLine(id);
    }

    public Student(int id,string name)
    {
        Console.WriteLine($"Id: {id} , Name: {name} ");
    }
}