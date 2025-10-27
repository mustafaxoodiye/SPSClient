using System;
using System.Net;
using System.Text;
using Newtonsoft.Json;

namespace SPSClient;

public class SPSService
{
    private readonly string BaseUrl = "http://10.10.4.26:9011/api/";
    private readonly string ApiKey = "123";

    public async Task<SPSApiResponse<PayeeVerificationResponse, string>> VerifyPayeeAccountAsync(PayeeVerificationRequest request)
    {
        var response = await PostRequestAsync<PayeeVerificationResponse>("Iso20022/VerifyAccount", request);

        return response;
    }

    public async Task<SPSApiResponse<TransferFundsResponse, string>> TransferFunds(TransferFundsRequest request)
    {
        var response = await PostRequestAsync<TransferFundsResponse>("Iso20022/TransferFunds", request);

        return response;
    }

    private async Task<SPSApiResponse<T, string>> PostRequestAsync<T>(string path, object req, string clientId = null) where T : class, new()
    {
        var result = new SPSApiResponse<T, string>();

        try
        {
            using (var client = new HttpClient { BaseAddress = new Uri(BaseUrl) })
            {
                client.DefaultRequestHeaders.Add("X-API-KEY", ApiKey);
                client.DefaultRequestHeaders.Add("X-Client-Id", clientId);

                var json = JsonConvert.SerializeObject(req);
                var request = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(path, request);

                var contentJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.BadRequest)
                {
                    result.Error.Message = $"An error occurred. Please try again later.";
                    result.Error.Details = "Status Code: " + response.StatusCode + " - " + contentJson;

                    return result;
                }

                var content = JsonConvert.DeserializeObject<SPSApiResponse<T, string>>(contentJson);
                if (content == null)
                {
                    result.Error.Message = $"An error occurred processing your request.";

                    return result;
                }

                if (content.IsSuccessful == false)
                {
                    result.Error.Message = content.Error?.Message ?? "Unprecedented error.";
                    result.Error.Details = content.Error?.Details;

                    return result;
                }

                result = content;

                return result;
            }
        }
        catch (Exception ex)
        {
            result.Error.Message = ex.Message;
            result.Error.Details = "Internal Error!!!";

            return result;
        }
    }
}


public class SPSApiResponse<T, U>
{
    public bool IsSuccessful { get; set; }
    public T? Data { get; set; }
    public ErrorDetails<U> Error { get; set; }

    public SPSApiResponse(T data = default)
    {
        Data = data;
        Error = new ErrorDetails<U>();
    }
}

public class ErrorDetails<U>
{
    public string? Message { get; set; }
    public U? Details { get; set; }
}