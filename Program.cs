namespace ASP_PracticeTask2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            var app = builder.Build();

            app.MapDefaultControllerRoute();

            app.UseStaticFiles();



            app.Run();
        }
    }
}
