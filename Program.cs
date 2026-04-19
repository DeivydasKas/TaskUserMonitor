using Microsoft.Extensions.DependencyInjection;
using TaskUserMonitor.Services;

namespace TaskUserMonitor
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            ConfigureServices(services);

            var provider = services.BuildServiceProvider();

            var form = provider.GetRequiredService<Form1>();

            Application.Run(form);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpClient("DummyJsonClient", client =>
            {
                client.BaseAddress = new Uri("https://dummyjson.com/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            services.AddTransient<ApiService>();
            services.AddTransient<HttpPlayGroundService>();
            services.AddTransient<TodoFilterService>();
            services.AddTransient<Form1>();
        }
    }
}