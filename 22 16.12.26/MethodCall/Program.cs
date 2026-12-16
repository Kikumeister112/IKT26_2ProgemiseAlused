namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Create an instance of the Counter class and test its methods
            Counter myCounter = new Counter();
            myCounter.Increment();
            myCounter.Increment();

            Console.WriteLine($"Current count: {myCounter.Value}"); // Output: 2

            myCounter.Decrement();
            Console.WriteLine($"Current count after decrement: {myCounter.Value}"); // Output: 1
        }
    }

    class Counter
    {
        // Property to hold the current count value
        public int Value { get; private set; } = 0;

        // Method to increase the count by 1
        public void Increment()
        {
            Value++;
        }

        // Method to decrease the count by 1
        public void Decrement()
        {
            Value--;
        }

        // Method to reset the count to 0
        public void Reset()
        {
            Value = 0;
        }
    }
}
