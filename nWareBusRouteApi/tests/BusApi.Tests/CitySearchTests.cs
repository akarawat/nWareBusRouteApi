using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using nWareBusRouteApi;         // สำหรับ Program class
using nWareBusRouteApi.Models;  // สำหรับ City, CityDatasetLoader

namespace BusApi.Tests
{
    public class CitySearchTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public CitySearchTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task Search_ReturnsCities_WhenQueryIsValid()
        {
            var response = await _client.GetAsync("/api/cities/search?q=Bangkok");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("Bangkok", content, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Search_ReturnsEmpty_WhenQueryIsEmpty()
        {
            var response = await _client.GetAsync("/api/cities/search?q=");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Equal("[]", content);
        }
    }
}
