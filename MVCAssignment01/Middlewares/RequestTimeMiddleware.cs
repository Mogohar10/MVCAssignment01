using System.Diagnostics;

namespace MVCAssignment01.Middlewares
{
    public class RequestTimeMiddleware
    {
        private readonly RequestDelegate next;

        public RequestTimeMiddleware(RequestDelegate next)
        {
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var stop = Stopwatch.StartNew();
            await next.Invoke(context);

            stop.Stop();
            Console.WriteLine($"{context.Request.Path} --> {stop.ElapsedMilliseconds}");
        }
    }
}
