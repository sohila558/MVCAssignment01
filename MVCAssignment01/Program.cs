namespace MVCAssignment01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            //app.MapGet("/", () => "Hello World!");
            //app.MapGet("/login", () => "u r signed in!");
            //app.MapGet("/login", SignIn);

            app.UseStaticFiles();

            // MVC
            app.MapControllerRoute
                (
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}"
                );

            app.Run();
        }

        public static string SignIn()
        {
            return $"u r signed in!";
        }
    }
}
