CheckVoterEligibility a1 = new CheckVoterEligibility();
a1.checkAge(11);

try
{
    a1.checkAge(5);
}
catch (AgeInValidExeption)
{
    Console.WriteLine("Age not found Exception handled");
}


//structures

// records
// Bank b1=new Bank("BoB",1234567890,"Podili");
// Console.WriteLine(b1.bName);
// Console.WriteLine(b1.accNo);
// Console.WriteLine(b1.brach);

// UpiPayment p=new UpiPayment();
// p.pay(10000);
// interface IPayment
// {
//     void pay(double amnt);
// }
// class UpiPayment:IPayment
// { public void pay(double amnt){
//     Console.WriteLine(amnt);
// }
// }
// Child ch1=new Child(21,"Akbar");
// ch1.display("gudivada");
// ch1.display("Vijayawada");

// class Parent
// {
//     public int age;
//     public string name;
//     public Parent(int age,string name)
//     {
//         this.age=age;
//         this.name=name;
//     }

//     public virtual void display(string address)
//     {
//         Console.WriteLine($"Parent class Method");
//         Console.WriteLine($"Name: {name} Age:  {age} Address: {address}");
//     }
// }

// class Child : Parent
// {
//     public Child(int a, string n):base(a,n){}
//     public override void display(string address)
//     {
//         base.display(address);
//         Console.WriteLine("parent class Method implemnted");
//     }
// }



// Student s1 = new Student("akbar", "akbar@gmail.com", 30);
// s1.displayDetails();

// Staff st1 = new Staff("Abdul Rahman", "abdul@gmail.com", 25);
// st1.displayDetails();

// Principal p1 = new Principal("Madhan", "madhan@gmail.com", 40);
// p1.displayDetails();

// Student s1 = new Student("Akbar","akbar@gmail.com",21);
// s1.DisplayDetails();
// s1.Study();
// s1.writeExam();
// Staff t1 = new Staff("ravi","ravi@gmail.com",30);
// t1.teach();
// t1.evaluate();
// Principle p1 = new Principle("Kumar","principle@gmail.com",50);
// p1.DisplayDetails();
// p1.manageCollege();



// new College();
// Console.WriteLine(College.uName);
// Console.WriteLine(College.address);
// Console.Write(College.testMethod());

// using Company.model;
// Employee e1=new Employee(empName:"Akbar",empId:102,salary:129090);
// e1.display();

// class Account
// {
//     public required string AccountHolderName;
//     private double balance;
//     protected int accountNo;
//     internal string branch;
//     protected required internal string bankName;
//     private protected string accountType;

// }