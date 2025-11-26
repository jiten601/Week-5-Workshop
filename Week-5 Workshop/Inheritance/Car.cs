namespace Week_5_Workshop.Inheritance
{
    public class Car : Vehicle
    {
        public int Seats { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed}, Seats: {Seats}");
        }

        internal void StartEngine()
        {
            throw new NotImplementedException();
        }

        internal void StopEngine()
        {
            throw new NotImplementedException();
        }
    }

}
