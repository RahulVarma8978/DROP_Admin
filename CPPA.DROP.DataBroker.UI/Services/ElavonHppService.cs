using CPPA.SharedKernel.DTOs.DataBrokers;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CPPA.DROP.DataBroker.UI.Services
{

    public class ElavonHppService
    {
        private readonly HttpClient _httpClient;
        private readonly ElavonConfigDto _config;

        public ElavonHppService(HttpClient httpClient, IOptions<ElavonConfigDto> options)
        {
            _httpClient = httpClient;
            _config = options.Value;
        }

        public async Task<string> GenerateLightboxTokenAsync(decimal amount, string returnUrl)
        {
            var form = new Dictionary<string, string>
        {
            { "ssl_merchant_id", _config.MerchantId },
            { "ssl_user_id", _config.UserId },
            { "ssl_pin", _config.Pin },
            { "ssl_transaction_type", "ccsale" },
            { "ssl_amount", amount.ToString("F2", CultureInfo.InvariantCulture) },
            { "ssl_show_form", "false" },
            { "ssl_result_format", "HTML" },
            { "ssl_return_url", returnUrl }
        };

            var response = await _httpClient.PostAsync(_config.ApiUrl, new FormUrlEncodedContent(form));
            var content = await response.Content.ReadAsStringAsync();

            var match = Regex.Match(content, @"ssl_txn_auth_token=(\w+)");
            return content.Length > 0 ? content : null;
        }

        public string GetPaymentUrl()
        {
            return _config.PaymentUrl;
        }

        public async Task<string> GenerateHostedTokenAsync(HppTokenRequest request)
        {
            var form = new Dictionary<string, string>
        {
            { "ssl_merchant_id", _config.MerchantId },
            { "ssl_user_id", _config.UserId },
            { "ssl_pin", _config.Pin },
            { "ssl_transaction_type", "ccsale" },
            { "ssl_amount", request.Amount },
            { "ssl_show_form", "true" },
            { "ssl_result_format", "HTML" },
            { "ssl_return_url", _config.ReturnUrl }
        };

            var response = await _httpClient.PostAsync(_config.ApiUrl, new FormUrlEncodedContent(form));
            var content = await response.Content.ReadAsStringAsync();

            // Look for the token inside response (HTML/XML parsing may be needed)
            //var match = Regex.Match(content, @"ssl_txn_auth_token=(\w+)");
            //return match.Success ? match.Groups[1].Value : null;
            return content.Length > 0 ? content : null;
        }
    }
}
