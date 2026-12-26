using Application.Interfaces;
using Application.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/exchange-rate")]
public class ExchangeRateController : ControllerBase
{
    private readonly IExchangeRateService _exchangeRateService;

    public ExchangeRateController(IExchangeRateService exchangeRateService)
    {
        _exchangeRateService = exchangeRateService;
    }

    /// <summary>Dólar oficial. Con isStale en true, es la última cotización conocida.</summary>
    [HttpGet]
    public async Task<ExchangeRateResponse> GetCurrent()
    {
        return await _exchangeRateService.GetCurrent();
    }
}
