
namespace WEBAPIUSINGSPCRUDAPP.Middleware
{
    public class IloggerMiddleware
    {
        private readonly RequestDelegate _requestDelegate;

        public IloggerMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("requesting through midddlware req incoming");
            await _requestDelegate(context);
            Console.WriteLine("recieve responsse through midddlware same req");
        }

    }

}
