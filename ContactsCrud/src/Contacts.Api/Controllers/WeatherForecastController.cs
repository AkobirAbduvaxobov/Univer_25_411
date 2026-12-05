using Contacts.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Contacts.Api.Controllers;

[ApiController]
[Route("api")]
public class WeatherForecastController : ControllerBase
{


    //[HttpGet] => api data olmoqchi bolsak
    //[HttpDelete] => o'chirish
    //[HttpPatch] => update kichik
    //[HttpPost] => create
    //[HttpPut] => katta update



    [HttpGet("books/get-all")]
    public List<Book> GetAllBooks()
    {
        var books = GetData();
        return books;
    }


    private List<Book> GetData()
    {
        return new List<Book>()
        {
            new Book()
            {
                Name = "O'tkan kunlar",
                MYear = 1926,
                Price = 25000
            },
            new Book()
            {
                Name = "Harry Poter",
                MYear = 1916,
                Price = 265000
            },
            new Book()
            {
                Name = "Clean code",
                MYear = 1996,
                Price = 89000
            },
        };
    }











    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet("weather-forecasts/get-weather-forecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}
