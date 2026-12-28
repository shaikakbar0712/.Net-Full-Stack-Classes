
delegate int Operation(int a, int b);

class MainClass
{
    public int Add(int a, int b)
    {
        return a+b;
    }
    public int Multiply(int a, int b)
    {
        return a*b;
    }

    public void performOperation()
    {
       Operation op=Add;
       Console.WriteLine(op(10,20));

       op=Multiply;
       Console.WriteLine(op(10,20));
    }
}

//multi Casting delegate 


delegate void Notification();

class Laptop
{
    void SendMail()
    {
            Console.WriteLine("Email Sent");          
    }
    void SendSMS()
    {
            Console.WriteLine("SMS Sent");       
    }
    public void Notify()
    {
        Notification notify=SendMail;
        notify+=SendSMS;

        notify();
        notify-=SendSMS;
        
        notify();

    }
}