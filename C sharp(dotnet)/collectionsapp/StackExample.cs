class StackExample
{
    public void display()
    {
        Stack<int> s1=new();
        s1.Push(10);
        s1.Push(20);
        s1.Push(30);
        s1.Push(40);
        Console.WriteLine(s1.Peek());
        

        foreach(int a in s1)
        {
            Console.Write($" {a}");
        }
        Console.WriteLine("\n");
    }
}