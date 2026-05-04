using System;
using System.IO;
using System.Net;
using System.Text;

public enum HttpVerb
{
	GET, POST, PUT, DELETE
}

namespace Nop.Plugin.Payments.Laybuy.Services
{
	public class RESTClient
	{
		public string EndPoint { get; set; }
		public HttpVerb Method { get; set; }
		public string ContentType { get; set; }
		public string PostData { get; set; }
		public string Credentials { get; set; }

		public RESTClient()
		{
			EndPoint = string.Empty;
			Method = HttpVerb.GET;
			ContentType = "application/json";
			PostData = string.Empty;
			Credentials = string.Empty;
		}

		public RESTClient(string endpoint)
		{
			EndPoint = endpoint;
			Method = HttpVerb.GET;
			ContentType = "application/json";
			PostData = string.Empty;
			Credentials = string.Empty;
		}

		public RESTClient(string endpoint, HttpVerb method)
		{
			EndPoint = endpoint;
			Method = method;
			ContentType = "application/json";
			PostData = string.Empty;
			Credentials = string.Empty;
		}

		public string MakeRequest()
		{
			return MakeRequest(string.Empty);
		}

		public string MakeRequest(string parameters)
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

			var request = (HttpWebRequest)WebRequest.Create(EndPoint + parameters);

			request.Headers.Add("Authorization", "Basic " + Credentials);
			request.Method = Method.ToString();
			request.ContentLength = 0;
			request.ContentType = ContentType;

			if (!string.IsNullOrEmpty(PostData) && Method == HttpVerb.POST)
			{
				var encoding = new UTF8Encoding();
				var bytes = Encoding.GetEncoding("iso-8859-1").GetBytes(PostData);
				request.ContentLength = bytes.Length;

				using (var writeStream = request.GetRequestStream())
				{
					writeStream.Write(bytes, 0, bytes.Length);
				}
			}

			using (var response = (HttpWebResponse)request.GetResponse())
			{
				var responseValue = string.Empty;

				if (response.StatusCode != HttpStatusCode.OK)
				{
					var message = String.Format("Request failed. Received HTTP {0}", response.StatusCode);
					throw new ApplicationException(message);
				}

				// grab the response
				using (var responseStream = response.GetResponseStream())
				{
					if (responseStream != null)
					{
						using (var reader = new StreamReader(responseStream))
						{
							responseValue = reader.ReadToEnd();
						}
					}
				}
				return responseValue;
			}
		}
	}
}
