using System.Diagnostics;

namespace MVC.CustomMiddlewares
{
    public class ReqTimingMiddleware
    {
        private readonly RequestDelegate _next;
        public ReqTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var startTime = Stopwatch.StartNew();
            Console.WriteLine("Started StopWatch");

            await _next.Invoke(context);
            startTime.Stop();

            Console.WriteLine($"Stopped StopWatch and Taken :{startTime.ElapsedMilliseconds} ms");
        }
    }
}
