using InteractivePlan.Models;
using Microsoft.AspNetCore.Mvc;

namespace InteractivePlan.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GaugePointsController : ControllerBase
    {
        [HttpGet(Name = "GetGaugePoints")]
        public List<GaugePoint> Get()
        {
            return new List<GaugePoint>() {

                new GaugePoint() { Id = 1 , Name = "F-55", State = GaugeState.Installed, X = 0.5, Y = 0.7},
                new GaugePoint() { Id = 2 , Name = "R-43", State = GaugeState.Planned, X = 0.2, Y = 0.4},
                new GaugePoint() { Id = 3 , Name = "C-78", State = GaugeState.Tested, X = 0.9, Y = 0.6},
            };
        }


    }
}
