using System.Net;
using System.Net.Http.Json;
using CorrelationId;
using GHLearning.SentrySample.WebApi;
using GHLearning.SentrySample.WebApi.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GHLearning.SentrySample.WebApiTests;

public sealed class AppTests
{
	/// <summary>
	/// An empty DSN turns the Sentry SDK off, so no event leaves the process.
	/// </summary>
	private sealed class IsolatedAppFactory(string environment = "Development") : WebApplicationFactory<InfoController>
	{
		protected override void ConfigureWebHost(IWebHostBuilder builder)
			=> builder
				.UseEnvironment(environment)
				.UseSetting("Sentry:Dsn", string.Empty);
	}

	[Fact]
	public async Task WeatherForecast_Returns_Five_Days_Without_Sending_To_Sentry()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/weatherforecast");

		Assert.False(SentrySdk.IsEnabled);
		Assert.Equal(5, forecasts!.Length);
		Assert.All(forecasts, x =>
		{
			Assert.InRange(x.TemperatureC, -20, 54);
			Assert.Equal(32 + (int)(x.TemperatureC / 0.5556), x.TemperatureF);
			Assert.NotNull(x.Summary);
		});
	}

	[Fact]
	public async Task Response_Carries_Given_Correlation_Id()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();
		client.DefaultRequestHeaders.Add(CorrelationIdOptions.DefaultHeader, "my-correlation-id");

		using var response = await client.GetAsync("/weatherforecast");

		Assert.Equal("my-correlation-id", Assert.Single(response.Headers.GetValues(CorrelationIdOptions.DefaultHeader)));
	}

	[Fact]
	public async Task Response_Carries_New_Correlation_Id_When_Missing()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		using var response = await client.GetAsync("/weatherforecast");

		Assert.True(Guid.TryParse(Assert.Single(response.Headers.GetValues(CorrelationIdOptions.DefaultHeader)), out _));
	}

	[Theory]
	[InlineData("Development", "/live", HttpStatusCode.OK)]
	[InlineData("Development", "/healthz", HttpStatusCode.OK)]
	[InlineData("Development", "/api/info", HttpStatusCode.OK)]
	[InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
	public async Task Endpoint_Responds(string environment, string path, HttpStatusCode expected)
	{
		using var factory = new IsolatedAppFactory(environment);
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}
}
