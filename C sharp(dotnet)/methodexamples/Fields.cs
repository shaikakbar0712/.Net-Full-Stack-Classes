class Staff
{
    public string name;
    public  static string collegeName = "SRGEC";
    public readonly int salary;
    public const string collegeEmail = "srgec@ac.in";

    public Staff(string name, int salary)
    {
        this.salary =salary ;
        this.name=name;
    }

   public void display()
    {
        Console.WriteLine(salary);
        Console.WriteLine(collegeEmail);
        Console.WriteLine(collegeName);
    }
}