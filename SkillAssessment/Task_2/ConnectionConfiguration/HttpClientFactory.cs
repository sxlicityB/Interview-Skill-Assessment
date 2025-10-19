using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillAssessment.Task_2.ConnectionConfiguration;

public static class HttpClientFactory
{
    public static HttpClient CreateUnsafeHttpClient()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true  //thanks for the tip)
        };

        return new HttpClient(handler);
    }

    public static String GetBaseUrl()
    {
        return "https://swapi.dev/api/"; // base url string
    }
}