namespace methodAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the Operation class
            Operation calc = new Operation();

            // Call the method using positional parameters
            calc.Calculate(5, 7);

            // Call the method using named parameters
            calc.Calculate(x: 5, y: 7);
        }
    }
}
