using System;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace atividade_app_estudos_webmobile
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
