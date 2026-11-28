using MVCAssignment01.Middlewares;

namespace MVCAssignment01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Used to add built-in services iside the container 

            builder.Services.AddControllersWithViews();



            var app = builder.Build();

            // Add Middlewares

            // Custom Middleware

            app.UseMiddleware<RequestTimeMiddleware>();

            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Hello");
            //    await next.Invoke(context);
            //    Console.WriteLine("Bye Bye");
            //}
            //);

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default2",
                pattern: "shop/{controller}/{action}"
                );

            app.MapControllerRoute(
                name: "default",
                pattern: "mvc/{controller=Home}/{action=Index}/{id:alpha:length(5)?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
