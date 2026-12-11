namespace InteractivePlan.Models
{
    public class GaugePoint
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }
        public GaugeState State { get; set; }
    }
}
