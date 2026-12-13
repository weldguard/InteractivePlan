namespace InteractivePlan.Models
{
    public class GaugePointDto
    {
        public string Name { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }
        public GaugeState State { get; set; }
    }
}
