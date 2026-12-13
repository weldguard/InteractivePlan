using InteractivePlan.Models;

namespace InteractivePlan.Services
{
    public class GaugePointService
    {
        private readonly List<GaugePoint> _points = new List<GaugePoint>() {

                new GaugePoint() { Id = 1 , Name = "F-55", State = GaugeState.Installed, X = 0.5, Y = 0.7},
                new GaugePoint() { Id = 2 , Name = "R-43", State = GaugeState.Planned, X = 0.2, Y = 0.4},
                new GaugePoint() { Id = 3 , Name = "C-78", State = GaugeState.Tested, X = 0.9, Y = 0.6},
            };

        private int _nextId;

        public GaugePointService()
        {
            _nextId = _points.Count == 0 ? 1 : _points.Max(p => p.Id) + 1;
        }

        public List<GaugePoint> GetAll()
        {
            return _points;
        }

        public void Add(GaugePointDto dto)
        {
            _points.Add(new GaugePoint { Name = dto.Name, State = dto.State, X = dto.X, Y = dto.Y, Id = _nextId++});
        }
    }
}
