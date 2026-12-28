class ArrayList<T>
{
    List<T> arr=new();
    public void push(T element)
    {
        arr.Add(element);
    }

    public void display()
    {
        foreach (T a in arr)
        {
            Console.Write($"{a} ");
        }
    }


    public void displayValue<N>(N value)
    {
        Console.WriteLine(value);
    }

}