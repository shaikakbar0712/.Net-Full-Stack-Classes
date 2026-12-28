class QueueExample
{
    public void display()
    {
        Queue<dynamic> q1=new();
        q1.Enqueue(10);
        q1.Enqueue("Hiiiiiiii");
        q1.Enqueue(true);
        q1.Enqueue(20);

        Console.WriteLine(q1.Peek());
        Console.WriteLine(q1.Dequeue());
        Console.WriteLine(q1.Peek());
        foreach(var v in q1)
        {
            Console.WriteLine(v);
        }

    }
}