using System.Diagnostics;

namespace Route_MVC.CustomMiddlewares
{
    public class RequestTimingMiddleware
    {

        private readonly RequestDelegate _next;
        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();


            Console.WriteLine("StopWatchStarted  ");

            await _next.Invoke(context);

            stopwatch.Stop();
            Console.WriteLine("Taken Time = " + stopwatch.ElapsedMilliseconds + " ms");

        }
    }
}
