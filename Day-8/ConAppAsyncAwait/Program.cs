using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ConAppAsyncAwait
{
    public class Program
    {
        public static async Task<string> DownloadPage(string url)
        {
            using (var httpClient = new HttpClient())
            {
                return await httpClient.GetStringAsync(url);
            }
        }
        public static void ProcessPage(List<string> urls)
        {
            Parallel.ForEach(urls, url =>
            {
                string page = DownloadPage(url).Result;
                Console.WriteLine($"Downloaded {url}. Web Page length is {page.Length} chars.");
            });
        }

        //public static string DownloadPage(string url)
        //{
        //    using (var httpClient = new HttpClient())
        //    {
        //        return httpClient.GetStringAsync(url).Result;
        //    }
        //}
        //public static void ProcessPage(List<string> urls)
        //{
        //    foreach(string url in urls)
        //    {
        //        string page = DownloadPage(url);
        //        Console.WriteLine($"Downloaded {url}. Web Page length is {page.Length} chars.");
        //    }
        //}
        static void Main(string[] args)
        {
            List<string> urls = new List<string>()
            {
                "https://ascendion.com/",
                "https://www.bbc.com/hindi",
                "https://www.espncricinfo.com/"
            };
            Console.WriteLine("Download URLs are Processing:");
            var startTime = DateTime.Now;
            ProcessPage(urls);
            var endTime = DateTime.Now;
            Console.WriteLine($"Time taken: Start time was {startTime} and End time was {endTime}");
            Console.ReadKey();
        }
    }
}
