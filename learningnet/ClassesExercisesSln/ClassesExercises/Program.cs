namespace ClassesExercises
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Sir,");

            Car chevvy = new Car(120);
            chevvy.DriveFaster(10);
            chevvy.DriveFaster(2);

            chevvy.DriveSlower(4);
            chevvy.DriveSlower(10);

            Car porsche = new Car(240);
            porsche.DriveFaster(120);

            porsche.DriveFaster(250);

            Console.WriteLine($"The Speed of the chevvy is: {chevvy.speed}km/h");
            Console.WriteLine($"and The Speed of the porsche is: {porsche.speed}km/h");

        }
    }
}
