using Microsoft.AspNetCore.Mvc;
using RemittanceAPI.Services;

namespace RemittanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly IExchangeRateService _exchangeRateService;

        public ExchangeRatesController(IExchangeRateService exchangeRateService)
        {
            _exchangeRateService = exchangeRateService;
        }

        [HttpGet("{fromCurrency}/{toCurrency}")]
        public async Task<IActionResult> GetExchangeRate(string fromCurrency, string toCurrency)
        {
            try
            {
                var rate = await _exchangeRateService.GetExchangeRateAsync(fromCurrency, toCurrency);
                return Ok(rate);
            }
            catch (Exception ex)
            {

                return BadRequest(new { message = "An error occurred while fetching the exchange rate.", details = ex.Message });
            }

        }
        [HttpGet()]
        public async Task<IActionResult> GetAllRates()
        {
            try
            {
                var rates = await _exchangeRateService.GetAllRatesAsync();
                return Ok(rates);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "An error occurred while fetching the exchange rates.", details = ex.Message });
            }
        }
    }
}