class User
{
    private string name;
    public string Name //ready-write
    {
        get { return name; }
        set { name = value; }
    }


    private string email;
    public String Email { get; set; } //auto implements

    private const string userName = "user@123";
    public string UserName    //ready-only
    {
        get
        {
            return userName;
        }
    }

    private String password;
    public String Password  //write-only
    {
        set { password = value; }
    }
    private string address;
    public string Address { get; init; }
    private string state;
    public string State { get; init; } //initialized only using constructor

    private int salary;
    private int bonus;
   
    public int totalSalary=>salary+bonus; //computed 

    public User(string address, string state, int salary, int bonus)
    {
        Address = address;
        State = state;
        this.bonus=bonus;
        this.salary=salary;
    }

}