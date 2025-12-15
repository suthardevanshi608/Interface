internal class Program
{
    interface IAnimal
    {
        void Sound();
    }
    class cat : IAnimal
    {
        public void Sound()
        {
            Console.WriteLine("Meow");
        }
    }
    private static void Main(string[] args)
    {
        IAnimal a = new cat();
        a.Sound();
    }
}