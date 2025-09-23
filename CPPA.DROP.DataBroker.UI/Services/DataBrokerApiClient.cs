using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.DTOs.Consumers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.DTOs.DataBrokers;
using CPPA.SharedKernel.DTOs.Zendesk;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Abstractions;
using Microsoft.Identity.Web;
using Newtonsoft.Json;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CPPA.DROP.DataBroker.UI.Services
{
    public class DataBrokerApiClient
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITokenAcquisition _tokenAcquisition;
        private readonly IConfiguration _configuration;
        private readonly IDownstreamApi _downstreamApi;
        public DataBrokerApiClient(
            IHttpClientFactory httpClientFactory,
            ITokenAcquisition tokenAcquisition,
            IConfiguration configuration,
            IDownstreamApi downstreamApi)
        {
            _httpClientFactory = httpClientFactory;
            _tokenAcquisition = tokenAcquisition;
            _configuration = configuration;
            _downstreamApi = downstreamApi;
        }

        public async Task<DataBrokerUserDto> GetDataBrokerUserAsync()
        {
           // var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // var response = await client.GetAsync($"api/databroker/user");


            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", 
                options => 
                {

                    options.RelativePath = "api/databroker/user";
                });

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    return await response.Content.ReadFromJsonAsync<DataBrokerUserDto>();
                }
            }
            throw new HttpRequestException($"Error fetching data broker");
        }

        public async Task<Guid> CreateDataBrokerUserV2Async(DataBrokerCreateDto dataBrokerUserDto)
        {
            dataBrokerUserDto.StatusCodeId = DataBrokerStatusIds.PendingApproval;
            //dataBrokerUserDto.CreatedBy = "System";
            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options =>
            {
                options.RelativePath = "api/databroker/user";
                options.HttpMethod = "Post";
            }, content: JsonContent.Create(dataBrokerUserDto));

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Guid>();
            }
            else
            {
                var content = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Error creating data broker user: {response.ReasonPhrase}");

            }

        }

        public async Task<Guid> CreateDataBrokerUserAsync(DataBrokerUserCreateDto dataBrokerUserDto)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            dataBrokerUserDto.Databroker.StatusCodeId = DataBrokerStatusIds.PendingApproval;
            // var response = await client.PostAsJsonAsync("api/databroker/user", dataBrokerUserDto);

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options =>
            {
                options.RelativePath = "api/databroker/user";
                options.HttpMethod = "Post";
            }, content: JsonContent.Create(dataBrokerUserDto));

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Guid>();
            }
            else
            {
                var content = await response.Content.ReadAsStringAsync();

            }
            throw new HttpRequestException($"Error creating data broker user: {response.ReasonPhrase}");
        }

        public async Task<bool> UpdateDataBrokerAsync(DataBrokerUpdateDto dataBrokerDto)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var response = await client.PutAsJsonAsync("api/databroker", dataBrokerDto);

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options =>
            {
                options.RelativePath = "api/databroker";
                options.HttpMethod = "Put";
            }, content: JsonContent.Create(dataBrokerDto));


            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            throw new HttpRequestException($"Error creating data broker user: {response.ReasonPhrase}");
        }

        public async Task<DataBrokerSnapshotDto> GetDataBrokerSnapshotAsync(Guid id)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // var response = await client.GetAsync($"api/databroker/snapshot/{id}");

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/databroker/snapshot/{id}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    return await response.Content.ReadFromJsonAsync<DataBrokerSnapshotDto>();
                }
            }
            throw new HttpRequestException($"Error fetching data broker questions");
        }

        public async Task<List<DataBrokerQuestionDto>> GetAnnualRegistrationQuestionsAsync()
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var response = await client.GetAsync($"api/databroker/annualregistrationquestions");

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/databroker/annualregistrationquestions");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    var questions = JsonConvert.DeserializeObject<List<DataBrokerQuestionDto>>(result);

                    return questions.OrderBy(x => x.PageNumber).ThenBy(x => x.Orderby.Value).ToList();
                }
            }
            throw new HttpRequestException($"Error fetching data broker");
        }

        public async Task<List<DataBrokerQuestionAnswerDto>> GetAnnualRegistrationAnswersAsync(Guid id)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // var response = await client.GetAsync($"api/databroker/annualregistrationanswers/{id}");

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/databroker/annualregistrationanswers/{id}");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    return await response.Content.ReadFromJsonAsync<List<DataBrokerQuestionAnswerDto>>();
                }
            }
            throw new HttpRequestException($"Error fetching data broker answers");
        }

        public async Task<bool> SaveAnnualRegistrationAnswersAsync(List<DataBrokerQuestionAnswerDto> answers)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);


            //var response = await client.PostAsJsonAsync("api/databroker/annualregistrationanswers", answers);

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options =>
            {
                options.RelativePath = "api/databroker/annualregistrationanswers";
                options.HttpMethod = "Post";
            }, content: JsonContent.Create(answers));

            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            throw new HttpRequestException($"Error saving data broker question answers: {response.ReasonPhrase}");
        }

        public async Task<List<LookUpCodeDto>> GetDataPreferenceOptions()
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var response = await client.GetAsync($"api/databroker/datapreferenceoptions");


            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/databroker/datapreferenceoptions");


            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    return await response.Content.ReadFromJsonAsync<List<LookUpCodeDto>>();
                }
            }
            throw new HttpRequestException($"Error fetching data preference options");
        }

        public async Task<DataBrokerKeyDto> GetDataBrokerKeyAsync(Guid id)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var response = await client.GetAsync($"api/databroker/requestkey/{id}");

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/databroker/requestkey/{id}");


            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    return await response.Content.ReadFromJsonAsync<DataBrokerKeyDto>();
                }
            }
            throw new HttpRequestException($"Error fetching data broker request key");
        }

        public async Task<bool> CreateRequestKeyAsync(DataBrokerKeyDto brokerKey)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var response = await client.PostAsJsonAsync("api/databroker/createrequestkey", brokerKey);

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options =>
            {
                options.RelativePath = "api/databroker/createrequestkey";
                options.HttpMethod = "Post";
            }, content: JsonContent.Create(brokerKey));


            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            throw new HttpRequestException($"Error saving data broker question answers: {response.ReasonPhrase}");
        }

        public async Task<FinancialYearDto> GetDueAmountAsync()
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            //var response = await client.GetAsync($"api/payment/dueAmount");

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/payment/dueAmount");


            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    return await response?.Content?.ReadFromJsonAsync<FinancialYearDto>();
                }
            }
            throw new HttpRequestException($"Error fetching due amount");
        }

        public async Task<bool> MakePaymentAsync(DatabrokerPaymentCreateDto payment)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var response = await client.PostAsJsonAsync("api/payment/makepayment", payment);

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options =>
            {
                options.RelativePath = "api/payment/makepayment";
                options.HttpMethod = "Post";
            }, content: JsonContent.Create(payment));


            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            throw new HttpRequestException($"Error making payment for data broker question: {response.ReasonPhrase}");
        }

        public async Task<List<LookUpCodeDto>> GetDropdownDataAsync(string name)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // var response = await client.GetAsync($"api/dropdown/{name}");

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/dropdown/{name}");


            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    var results = JsonConvert.DeserializeObject<List<LookUpCodeDto>>(result);

                    return results.OrderBy(x => x.Order).ToList();
                }
            }
            throw new HttpRequestException($"Error fetching dropdown");
        }

        public async Task<List<CountryListDto>> GetCountryListDataAsync()
        {
            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/country/List");

            var result6 = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    var results = JsonConvert.DeserializeObject<List<CountryListDto>>(result);

                    return results.ToList();
                }
            }
            throw new HttpRequestException($"Error fetching dropdown");
        }

        public async Task<List<DatabrokerPaymentDto>> GetDatabrokerPaymentsAsync(string id)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var response = await client.GetAsync($"api/databroker/payments/{id}");

            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options => options.RelativePath = $"api/databroker/payments/{id}");


            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    return null;
                }
                else
                {
                    var results = JsonConvert.DeserializeObject<List<DatabrokerPaymentDto>>(result);

                    return results.OrderByDescending(x => x.PaymentDate).ToList();
                }
            }
            throw new HttpRequestException($"Error fetching dropdown");
        }

        public async Task<ApiResult> CreateZendeskTicketAsync(ContactFormModel request)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var response = await client.PostAsJsonAsync("api/zendesk/create", request);


            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options =>
            {
                options.RelativePath = "api/zendesk/create";
                options.HttpMethod = "Post";
            }, content: JsonContent.Create(request));



            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ApiResult>();
            }

            throw new HttpRequestException($"Error creating Zendesk ticket: {response.ReasonPhrase}");
        }


        public async Task<byte[]> GetDatabrokerPaymentInvoiceAsync(string id)
        {
            //var client = _httpClientFactory.CreateClient("DataBrokerApi");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForAppAsync(_configuration.GetValue<string>("Api:Scopes"));
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var scopes = _configuration["Api:Scopes"]?.Split(" ");
            //var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(scopes);
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            //var stream = await client.GetStreamAsync($"api/invoice/receipt/{id}");


            var response = await _downstreamApi.CallApiForUserAsync("DataBrokerApi", options =>
            {
                options.RelativePath = $"api/invoice/receipt/{id}";
            });

            var stream = response.Content.ReadAsStream();   

            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            var bytes = ms.ToArray();

            return bytes;
            //var base64 = Convert.ToBase64String(bytes);

            //if (!string.IsNullOrEmpty(base64))
            //{
            //    return base64;
            //}
            throw new HttpRequestException($"Error fetching invoice");
        }
    }
}



//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using CPPA.Domain.Entities.CpaaAdmin;
//using CPPA.SharedKernel.DTOs.DataBrokers;
//using Newtonsoft.Json;

//namespace CPPA.DROP.DataBroker.UI.Services
//{
//    public class DataBrokerApiClient
//    {
//        private readonly IHttpClientFactory _httpClientFactory;

//        public DataBrokerApiClient(IHttpClientFactory httpClientFactory)
//        {
//            _httpClientFactory = httpClientFactory;
//        }

//        public async Task<DataBrokerUserDto> GetDataBrokerUserAsync()
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/databroker/user");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    return await response.Content.ReadFromJsonAsync<DataBrokerUserDto>();
//                }
//            }
//            throw new HttpRequestException($"Error fetching data broker");
//        }

//        public async Task<Guid> CreateDataBrokerUserAsync(DataBrokerUserCreateDto dataBrokerUserDto)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            dataBrokerUserDto.Databroker.StatusCodeId = DataBrokerStatusIds.PendingApproval;
//            var response = await client.PostAsJsonAsync("api/databroker/user", dataBrokerUserDto);
//            if (response.IsSuccessStatusCode)
//            {
//                return await response.Content.ReadFromJsonAsync<Guid>();
//            }
//            throw new HttpRequestException($"Error creating data broker user: {response.ReasonPhrase}");
//        }

//        public async Task<bool> UpdateDataBrokerAsync(DataBrokerUpdateDto dataBrokerDto)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.PutAsJsonAsync("api/databroker", dataBrokerDto);
//            if (response.IsSuccessStatusCode)
//            {
//                return true;
//            }
//            throw new HttpRequestException($"Error creating data broker user: {response.ReasonPhrase}");
//        }

//        public async Task<DataBrokerSnapshotDto> GetDataBrokerSnapshotAsync(Guid id)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/databroker/snapshot/{id}");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    return await response.Content.ReadFromJsonAsync<DataBrokerSnapshotDto>();
//                }
//            }
//            throw new HttpRequestException($"Error fetching data broker questions");
//        }

//        public async Task<List<DataBrokerQuestionDto>> GetAnnualRegistrationQuestionsAsync()
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/databroker/annualregistrationquestions");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    var questions = JsonConvert.DeserializeObject<List<DataBrokerQuestionDto>>(result);

//                    return questions.OrderBy(x => x.PageNumber).ThenBy(x => x.Orderby.Value).ToList();
//                }
//            }
//            throw new HttpRequestException($"Error fetching data broker");
//        }

//        public async Task<List<DataBrokerQuestionAnswerDto>> GetAnnualRegistrationAnswersAsync(Guid id)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/databroker/annualregistrationanswers/{id}");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    return await response.Content.ReadFromJsonAsync<List<DataBrokerQuestionAnswerDto>>();
//                }
//            }
//            throw new HttpRequestException($"Error fetching data broker answers");
//        }

//        public async Task<bool> SaveAnnualRegistrationAnswersAsync(List<DataBrokerQuestionAnswerDto> answers)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.PostAsJsonAsync("api/databroker/annualregistrationanswers", answers);
//            if (response.IsSuccessStatusCode)
//            {
//                return true;
//            }
//            throw new HttpRequestException($"Error saving data broker question answers: {response.ReasonPhrase}");
//        }

//        public async Task<List<LookUpCodeDto>> GetDataPreferenceOptions()
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/databroker/datapreferenceoptions");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    return await response.Content.ReadFromJsonAsync<List<LookUpCodeDto>>();
//                }
//            }
//            throw new HttpRequestException($"Error fetching data preference options");
//        }

//        public async Task<DataBrokerKeyDto> GetDataBrokerKeyAsync(Guid id)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/databroker/requestkey/{id}");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    return await response.Content.ReadFromJsonAsync<DataBrokerKeyDto>();
//                }
//            }
//            throw new HttpRequestException($"Error fetching data broker request key");
//        }

//        public async Task<bool> CreateRequestKeyAsync(DataBrokerKeyDto brokerKey)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.PostAsJsonAsync("api/databroker/createrequestkey", brokerKey);
//            if (response.IsSuccessStatusCode)
//            {
//                return true;
//            }
//            throw new HttpRequestException($"Error saving data broker question answers: {response.ReasonPhrase}");
//        }

//        public async Task<FinancialYearDto> GetDueAmountAsync()
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/payment/dueAmount");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    return await response?.Content?.ReadFromJsonAsync<FinancialYearDto>();
//                }
//            }
//            throw new HttpRequestException($"Error fetching due amount");
//        }

//        public async Task<bool> MakePaymentAsync(DatabrokerPaymentCreateDto payment)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.PostAsJsonAsync("api/payment/makepayment", payment);
//            if (response.IsSuccessStatusCode)
//            {
//                return true;
//            }
//            throw new HttpRequestException($"Error making payment for data broker question: {response.ReasonPhrase}");
//        }

//        public async Task<List<LookUpCodeDto>> GetDropdownDataAsync(string name)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/dropdown/{name}");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    var results = JsonConvert.DeserializeObject<List<LookUpCodeDto>>(result);

//                    return results.OrderBy(x => x.Order).ToList();
//                }
//            }
//            throw new HttpRequestException($"Error fetching dropdown");
//        }

//        public async Task<List<DatabrokerPaymentDto>> GetDatabrokerPaymentsAsync(string id)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");
//            var response = await client.GetAsync($"api/databroker/payments/{id}");
//            if (response.IsSuccessStatusCode)
//            {
//                var result = await response.Content.ReadAsStringAsync();

//                if (string.IsNullOrEmpty(result))
//                {
//                    return null;
//                }
//                else
//                {
//                    var results = JsonConvert.DeserializeObject<List<DatabrokerPaymentDto>>(result);

//                    return results.OrderByDescending(x => x.PaymentDate).ToList();
//                }
//            }
//            throw new HttpRequestException($"Error fetching dropdown");
//        }

//        public async Task<byte[]> GetDatabrokerPaymentInvoiceAsync(string id)
//        {
//            var client = _httpClientFactory.CreateClient("DataBrokerApi");

//            var stream = await client.GetStreamAsync($"api/invoice/receipt/{id}");
//            using var ms = new MemoryStream();
//            await stream.CopyToAsync(ms);
//            var bytes = ms.ToArray();

//            return bytes;
//            //var base64 = Convert.ToBase64String(bytes);

//            //if (!string.IsNullOrEmpty(base64))
//            //{
//            //    return base64;
//            //}
//            throw new HttpRequestException($"Error fetching invoice");
//        }
//    }
//}
