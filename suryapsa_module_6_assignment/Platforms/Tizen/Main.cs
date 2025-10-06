using System;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace suryapsa_module_6_assignment
{
    internal class Program : MauiApplication
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        static void Main(string[] args)
        {
            var app = new Program();
            app.Run(args);
        }
    }
}
