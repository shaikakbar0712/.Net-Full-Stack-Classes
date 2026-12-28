class AgeInValidExeption : Exception
{
    public string errorMessage;
    public AgeInValidExeption(string errorMessage)
    {
        this.errorMessage = errorMessage;
    }
}
class CheckVoterEligibility
{
    int age;
    public void checkAge(int age)
    {
        if (age > 18)
        {
            Console.WriteLine("Your Eligible to vote");
        }
        else
        {
            throw new AgeInValidExeption("invalid Age");
        }
    }
}