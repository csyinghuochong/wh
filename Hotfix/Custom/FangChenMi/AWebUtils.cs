using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace ET
{
	public static class AWebUtils
	{
		public static async ETTask<string> OnWebRequestGet(string url, Dictionary<string, string> heads = null)
		{
			ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
			using HttpClient httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
			if (heads != null)
			{
				foreach (var kv in heads)
				{
					httpClient.DefaultRequestHeaders.Add(kv.Key, kv.Value);
				}
			}

			using HttpResponseMessage response = await httpClient.GetAsync(url);
			return await response.Content.ReadAsStringAsync();
		}

		public static async ETTask<string> OnWebRequestPost_FangChenMi(string url, string body, string ContentType, Dictionary<string, string> dic)
		{
			ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

			using HttpClient httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
			httpClient.DefaultRequestHeaders.Clear();
			foreach (var kv in dic)
			{
				httpClient.DefaultRequestHeaders.Add(kv.Key, kv.Value);
			}

			using HttpContent httpContent = new StringContent(body);
			httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

			using HttpResponseMessage response = await httpClient.PostAsync(url, httpContent);
			string statusCode = response.StatusCode.ToString();
			if (response.IsSuccessStatusCode)
			{
				string result = await response.Content.ReadAsStringAsync();
				return result;
			}
			else
			{
				return statusCode;
			}

			//byte[] bs = Encoding.UTF8.GetBytes(body);
			//HttpWebRequest req = null; // (HttpWebRequest)HttpWebRequest.Create(url);
			//req.Method = "POST";
			//req.ContentType = ContentType;
			//req.ContentLength = bs.Length;
			//req.ProtocolVersion = HttpVersion.Version10;
			//foreach (var kv in dic)
			//{
			//	req.Headers.Add(kv.Key, kv.Value);
			//}
			//try
			//{
			//	using (Stream reqStream = req.GetRequestStream())
			//	{
			//		reqStream.Write(bs, 0, bs.Length);
			//		using (WebResponse wr = req.GetResponse())
			//		{
			//			return new StreamReader(wr.GetResponseStream(), Encoding.UTF8).ReadToEnd();
			//		}
			//	}
			//}
			//catch (System.Net.WebException ex)
			//{
			//	if (ex.Response != null)
			//	{
			//		string result = string.Empty;
			//		//响应流
			//		var mResponse = ex.Response as HttpWebResponse;
			//		var responseStream = mResponse.GetResponseStream();
			//		if (responseStream != null)
			//		{
			//			var streamReader = new StreamReader(responseStream, Encoding.GetEncoding(65001));
			//			//获取返回的信息
			//			result = streamReader.ReadToEnd();
			//			streamReader.Close();
			//			responseStream.Close();
			//		}
			//		Console.WriteLine($"{url} 返回错误信息" + result);
			//		return result;
			//	}
			//	else
			//	{
			//		Console.WriteLine($"{url} 返回错误信息" + ex);
			//		return ex.Message;
			//	}
			//}
		}

		public static string OnWebRequestPost(string url, string body, string ContentType, Dictionary<string, string> dic)
		{
			ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
			byte[] bs = Encoding.UTF8.GetBytes(body);

			HttpWebRequest req = null; // (HttpWebRequest)HttpWebRequest.Create(url);
			req.Method = "POST";
			req.ContentType = ContentType;
			req.ContentLength = bs.Length;
			req.ProtocolVersion = HttpVersion.Version10;
			foreach (var kv in dic)
			{
				req.Headers.Add(kv.Key, kv.Value);
			}
			try
			{
				using (Stream reqStream = req.GetRequestStream())
				{
					reqStream.Write(bs, 0, bs.Length);
					using (WebResponse wr = req.GetResponse())
					{
						return new StreamReader(wr.GetResponseStream(), Encoding.UTF8).ReadToEnd();
					}
				}
			}
			catch (System.Net.WebException ex)
			{
				if (ex.Response != null)
				{
					string result = string.Empty;
					//响应流
					var mResponse = ex.Response as HttpWebResponse;
					var responseStream = mResponse.GetResponseStream();
					if (responseStream != null)
					{
						var streamReader = new StreamReader(responseStream, Encoding.GetEncoding(65001));
						//获取返回的信息
						result = streamReader.ReadToEnd();
						streamReader.Close();
						responseStream.Close();
					}
					Console.WriteLine($"{url} 返回错误信息" + result);
					return result;
				}
				else
				{
					Console.WriteLine($"{url} 返回错误信息" + ex);
					return ex.Message;
				}
			}
		}
	}
}