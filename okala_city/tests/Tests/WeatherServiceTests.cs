using Xunit;
using okala_city.Application.Interfaces;
using okala_city.Application.Services;
using okala_city.Application.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace okala_city.Tests;

public class WeatherServiceTests
{
    [Fact]
    public async Task GetWeatherAndAirQualityAsync_ShouldConvertTemperatureFromKelvinToCelsius()
    {
        // Arrange
        var mockClient = new Mock<IOpenWeatherMapClient>();
        var service = new WeatherService(mockClient.Object);
        var cityName = "TestCity";
        var coordinates = new Coordinates(10.0, 20.0);
        
        // Kelvin for 27 degrees Celsius (27 + 273.15 = 300.15)
        const double kelvinTemp = 300.15; 
        const double expectedCelsius = 27.00; // Rounded to 2 decimal places

        var weatherDto = new OpenWeatherMapCurrentWeatherDto(
            Coord: new CoordDto(20.0, 10.0),
            Main: new MainDto(kelvinTemp, 60),
            Wind: new WindDto(5.0)
        );

        var airPollutionDto = new OpenWeatherMapAirPollutionDto(
            List: new List<AirPollutionListDto>
            {
                new AirPollutionListDto(
                    Main: new AirPollutionMainDto(2),
                    Components: new ComponentsDto(1.0, 0.0, 0.0, 0.0, 10.0, 10.0, 10.0, 0.0)
                )
            }
        );

        mockClient.Setup(c => c.GetCoordinatesAsync(cityName)).ReturnsAsync(coordinates);
        mockClient.Setup(c => c.GetCurrentWeatherAsync(coordinates)).ReturnsAsync(weatherDto);
        mockClient.Setup(c => c.GetAirPollutionAsync(coordinates)).ReturnsAsync(airPollutionDto);

        // Act
        var result = await service.GetWeatherAndAirQualityAsync(cityName);

        // Assert
        Assert.Equal(expectedCelsius, result.TemperatureCelsius);
        Assert.Equal(60, result.HumidityPercent);
        Assert.Equal(5.0, result.WindSpeedMetersPerSecond);
        Assert.Equal(2, result.AirQualityIndex);
        Assert.Equal(coordinates, result.Coordinates);
    }

    [Fact]
    public async Task GetWeatherAndAirQualityAsync_ShouldThrowException_WhenCityNotFound()
    {
        // Arrange
        var mockClient = new Mock<IOpenWeatherMapClient>();
        var service = new WeatherService(mockClient.Object);
        var cityName = "NonExistentCity";

        mockClient.Setup(c => c.GetCoordinatesAsync(cityName)).ThrowsAsync(new KeyNotFoundException());

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetWeatherAndAirQualityAsync(cityName));
    }
}
