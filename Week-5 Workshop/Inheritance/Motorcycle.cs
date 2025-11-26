namespace Week_5_Workshop.Inheritance
{
    public class Motorcycle : Vehicle
    {
        public string Type { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed}, Type: {Type}");
        }
    }

}
