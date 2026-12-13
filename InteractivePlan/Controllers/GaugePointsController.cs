using InteractivePlan.Models;
using InteractivePlan.Services;
using Microsoft.AspNetCore.Mvc;

namespace InteractivePlan.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GaugePointsController : ControllerBase
    {
        private readonly GaugePointService _service;

        public GaugePointsController(GaugePointService service)
        {
            _service = service;
        }

        [HttpGet(Name = "GetGaugePoints")]
        public List<GaugePoint> Get()
        {
            return _service.GetAll();
        }

        [HttpPost(Name = "AddGaugePoint")]
        public void Post(GaugePointDto dto)
        {
            _service.Add(dto);
        }
    }
}
