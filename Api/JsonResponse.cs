using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swift_Bill.Api
{
    class JsonResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public object data { get; set; }

        public static JsonResponse Ok(object data = null, string message = "OK")
        {
            return new JsonResponse
            {
                success = true,
                message = message,
                data = data
            };
        }

        public static JsonResponse Fail(string message = "Error", object data = null)
        {
            return new JsonResponse
            {
                success = false,
                message = message,
                data = data
            };
        }
    }
}
