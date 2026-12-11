namespace InteractivePlan.Models
{
    public class GaugePoint
    {
        public int Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public GaugeState State { set; get; }
    }
}
