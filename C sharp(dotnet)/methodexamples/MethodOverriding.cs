// 
// using System.Net.NetworkInformation;
// 
// class Parent
// {
//     virtual public  void Display()
//     {
//         Console.WriteLine("This is Display Method present in Parent Class");
//     }
// }
// 
// class Child : Parent
// {
//     override  public  void Display()
//     {
//         Console.WriteLine("overridden display method");
//     }
//   
// }


class Parent
{
    public void Display()
    {
        Console.WriteLine("This is Display Method present in Parent Class");
    }
    public void getStdDetails()
    {
        Console.WriteLine("getStdDetails method present in Parent Class");
    }
}

class Child : Parent
{
    public void testMethod()
    {
        Console.WriteLine("testMethod method present in Child Class");
    }
}