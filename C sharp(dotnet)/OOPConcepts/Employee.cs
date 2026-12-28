namespace Company.model
{
    public class Employee
    {
        int EmpId;
        string empName;
        double salary;

        public Employee(int empId, string empName, double salary)
        {
            EmpId = empId;
            this.empName = empName;
            this.salary = salary;
        }

       internal void display()
        {
            Console.WriteLine("This is Employee model");
            Console.WriteLine($"EmpId:{EmpId},Name:{empName}, Salary:{salary}");
        }
    }
}