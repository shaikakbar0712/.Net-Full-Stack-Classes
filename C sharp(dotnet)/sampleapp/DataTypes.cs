
namespace dataTypesExample
{


    enum gender
    {
        MALE,
        FEMALE,
        OTHERS
    }

    struct Location
    {
      public double Latitude;
      public double Longitude;

    }


    class DataTypes
    {
        public void displayAllTypes()
        {
            int a = 10;
            byte b = 252;
            sbyte c = 41;
            char ch = '$';
            float f = 4567.567890f;
            long ln = 3254656789045665L;
            bool bh = true;
            decimal price = 521563.666738M;


            Console.WriteLine(f);
            Console.WriteLine(price);
            Console.WriteLine(bh);
            Console.WriteLine(ln);
            Console.WriteLine(a);
            Console.WriteLine(ch);
            Console.WriteLine(byte.MaxValue);
            Console.WriteLine(byte.MinValue);
            Console.WriteLine("---sbyte------");

            Console.WriteLine(sbyte.MaxValue);
            Console.WriteLine(sbyte.MinValue);


        }
    }
}