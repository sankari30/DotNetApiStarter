using Microsoft.AspNetCore.Mvc;

namespace DotNetApiStarter.Api.Controllers
{
    public class WeatherForecastController
    {
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IEnumerable<string> Get()
        {
            _logger.LogInformation("Weather API called at {Time}", DateTime.Now);

            return new string[] { "Sunny", "Cloudy" };
        }

    }
}
