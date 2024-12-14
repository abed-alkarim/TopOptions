using System.Net.Http;
using System.Threading.Tasks;

namespace TopOptions.Infrastructure.Moduls.HttpRequests
{
	public interface IHttpRequestService
	{
		void AddOrSetHeader(string key, string value);
		void AddOrSetQueryParams(string key, string value);

		Task<UnionResponse<TSuccess, TError>> SendRequest<TSuccess, TError>(
			string url, HttpMethod method, IBaseRequestBody reqBody = null
		);

		Task<Response> SendRequest(string url, HttpMethod method, IBaseRequestBody reqBody = null);
	}
}
