using System.Net;

namespace LafargeAfrica.Models
{
    public class Response<T>
    {
        public T Data { get; set; }  
        public bool Success { get; set; }
        public string Message { get; set; }
        public HttpStatusCode StatusCode { get; set; }

    }
}
