record User(int UId, string uName , string email, long phoneNo, string address);
record Orders(int OId , int UId , string order_status, string order_Date);


class DictionaryExample
{
    public void display()
    {


        // Console.WriteLine("Enter any String");
        // int.TryParse(Console.ReadLine(), out int ab);
        // Console.WriteLine($"Entered Input : {ab}");


        Dictionary<object, object> d1 = new();
        d1.Add(1, "rani");
        d1.Add(2, "vivek");
        d1.TryAdd(2, "rajesh");
        d1.Add(3, "harsha");
        d1.Add(4, "Mahesh");
        d1.Add(5, "kalyani");
        d1.Add("h", null);

        d1.TryGetValue(1, out object a);
        Console.WriteLine(a);
        Console.WriteLine(d1[5]);
        Console.WriteLine(d1.Count);

        foreach (var d in d1)
        {
            Console.WriteLine($"{d.Key}: {d.Value}");
        }
    }
}