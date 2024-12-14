
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Infrastructure.Moduls.HttpRequests
{
	public interface IBaseRequestBody
	{
	}
 	public class Customer
	{
		public string first_name { get; set; }
		public string middle_name { get; set; }
		public string last_name { get; set; }
		public string email { get; set; }
		public Phone phone { get; set; }
	}

	public class Metadata
	{
		public string udf1 { get; set; }
		public string udf2 { get; set; }
	}

	public class Phone
	{
		public string country_code { get; set; }
		public string number { get; set; }
	}

	public class Post
	{
		public string url { get; set; }
	}

	public class Receipt
	{
		public string id { get; set; }
		public bool email { get; set; }
		public bool sms { get; set; }
	}

	public class Redirect
	{
		public string url { get; set; }
	}

	public class Reference
	{
		public string track { get; set; }
		public string payment { get; set; }
		public string gateway { get; set; }
		public string acquirer { get; set; }
		public string transaction { get; set; }
		public string order { get; set; }
	}

	public class Merchant
	{
		public string id { get; set; }
	}



	public class ChargeRequestDto
	{
		public decimal amount { get; set; }
		public string currency { get; set; }
		public bool threeDSecure { get; set; }
		public bool save_card { get; set; }
		public string description { get; set; }
		public string statement_descriptor { get; set; }
		public Metadata metadata { get; set; }
		public Reference reference { get; set; }
		public Receipt receipt { get; set; }
		public Customer customer { get; set; }
		public Merchant merchant { get; set; }
		public Source source { get; set; }
		public Post post { get; set; }
		public Redirect redirect { get; set; }
	}


	public class Auto
	{
		public int time { get; set; }
		public string type { get; set; }
	}


	public class Response1
	{
		public string code { get; set; }
		public string message { get; set; }
	}

	public class ResponseChargeApi
	{
		public string @object { get; set; }
		public bool live_mode { get; set; }
		public string api_version { get; set; }
		public string id { get; set; }
		public string status { get; set; }
		public decimal amount { get; set; }
		public string currency { get; set; }
		public bool threeDSecure { get; set; }
		public bool save_card { get; set; }
		public string description { get; set; }
		public string statement_descriptor { get; set; }
		public Metadata metadata { get; set; }
		public Transaction transaction { get; set; }
		public Reference reference { get; set; }
		public Response1 response { get; set; }
		public Receipt receipt { get; set; }
		public Customer customer { get; set; }
		public Source source { get; set; }
		public Post post { get; set; }
		public Redirect redirect { get; set; }
	}

	public class Source
	{
		public string @object { get; set; }
		public string id { get; set; }
	}

	public class Transaction
	{
		public string authorization_id { get; set; }
		public string timezone { get; set; }
		public string created { get; set; }
		public string url { get; set; }
	}


	public class JsonRequestBody : StringContent, IBaseRequestBody
	{
		public JsonRequestBody(object content)
			: this(JsonConvert.SerializeObject(content, new JsonSerializerSettings
			{
				ContractResolver = new CamelCasePropertyNamesContractResolver()
			}))
		{
		}

		public JsonRequestBody(string content)
			: base(content, Encoding.UTF8, "application/json")
		{
		}

		public JsonRequestBody(string content, Encoding encoding)
			: base(content, encoding)
		{
		}

		public JsonRequestBody(string content, Encoding encoding, string mediaType)
			: base(content, encoding, mediaType)
		{
		}
	}

	public class FormDataRequestBody : FormUrlEncodedContent, IBaseRequestBody
	{
		public FormDataRequestBody(IEnumerable<KeyValuePair<string, string>> nameValueCollection)
			: base(nameValueCollection)
		{
		}
	}



	public class Response
	{
		public bool Success { get; set; }
		public int StatusCode { get; set; }
	}

	public class UnionResponse<TSuccess, TError> : Response
	{
		public TSuccess SuccessResult { get; set; }
		public TError ErrorResult { get; set; }
	}

	public class HttpRequestService : IHttpRequestService
	{
		private readonly HttpClient _httpClient;
		private readonly JsonSerializerSettings _serializerSettings;
		private readonly Dictionary<string, string> _headers;
		private readonly Dictionary<string, string> _queryParams;

		public HttpRequestService(IHttpClientFactory clientFactory)
		{
			_httpClient = clientFactory.CreateClient();
			_headers = new Dictionary<string, string>();
			_queryParams = new Dictionary<string, string>();
			_serializerSettings = new JsonSerializerSettings
			{
				ContractResolver = new CamelCasePropertyNamesContractResolver()
			};
		}

		public void AddOrSetHeader(string key, string value)
		{
			_headers[key] = value;
		}

		public void AddOrSetQueryParams(string key, string value)
		{
			_queryParams[key] = value;
		}

		public async Task<UnionResponse<TSuccess, TError>> SendRequest<TSuccess, TError>(string url, HttpMethod method, IBaseRequestBody reqBody = null)
		{
			var result = await Send(url, method, reqBody);
			_headers.Clear();

			var resContent = await result.Content.ReadAsStringAsync();
			if (result.IsSuccessStatusCode)
			{
				return new UnionResponse<TSuccess, TError>
				{
					StatusCode = (int)result.StatusCode,
					Success = true,
					SuccessResult = JsonConvert.DeserializeObject<TSuccess>(resContent, _serializerSettings)
				};
			}

			return new UnionResponse<TSuccess, TError>
			{
				ErrorResult = JsonConvert.DeserializeObject<TError>(resContent, _serializerSettings)
			};
		}

		public async Task<Response> SendRequest(string url, HttpMethod method, IBaseRequestBody reqBody = null)
		{
			var result = await Send(url, method, reqBody);
			_headers.Clear();
			if (result.IsSuccessStatusCode)
			{
				return new Response
				{
					StatusCode = (int)result.StatusCode,
					Success = true
				};
			}

			return new Response
			{
				StatusCode = (int)result.StatusCode,
				Success = false
			};
		}

		#region PrivateHelpers

		private async Task<HttpResponseMessage> Send(string url, HttpMethod method, IBaseRequestBody reqBody = null)
		{
			if (_queryParams.Any())
			{
				url = url + "?";

				foreach (var queryParam in _queryParams)
				{
					url = url + queryParam.Key + "=" + queryParam.Value + "&";
				}

			}

			var message = new HttpRequestMessage
			{
				RequestUri = new Uri(url),
				Method = method
			};

			if (_headers.Any())
			{
				foreach (var header in _headers)
				{
					message.Headers.Add(header.Key, header.Value);
				}
			}

			if (reqBody != null)
			{
				if (reqBody is JsonRequestBody body)
				{
					message.Content = body;
				}
				else
				{
					message.Content = (FormDataRequestBody)reqBody;
				}
			}

			return await _httpClient.SendAsync(message);
		}

		#endregion
	}
}