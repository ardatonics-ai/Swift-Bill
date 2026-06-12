using System.Net;
using System.Threading.Tasks;

namespace Swift_Bill.Api
{
    public delegate Task RouteHandler(HttpListenerContext context);
}