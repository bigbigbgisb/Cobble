using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Cobble.Services
{
    public class ApiClient
    {
        private const string ServerUrl = "https://zpnjgtga-1145.devbridge-s2.hwtunnel.com";
        public HttpClient HttpClient { get; init; } = new()
        {
            BaseAddress = new Uri(ServerUrl)
        };
    }
}
