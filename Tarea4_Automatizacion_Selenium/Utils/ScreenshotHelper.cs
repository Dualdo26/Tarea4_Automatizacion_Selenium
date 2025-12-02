using OpenQA.Selenium;
using System;
using System.IO;

namespace Tarea4SeleniumAwesomeQA.Utils
{
    public class ScreenshotHelper
    {
        private static readonly string ScreenshotPath = Path.Combine(
            Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName,
            "Screenshots"
        );

        public static void TakeScreenshot(IWebDriver driver, string fileName)
        {
            try
            {
                // Crear directorio si no existe
                if (!Directory.Exists(ScreenshotPath))
                {
                    Directory.CreateDirectory(ScreenshotPath);
                }

                var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                var fullPath = Path.Combine(ScreenshotPath, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                screenshot.SaveAsFile(fullPath);

                Console.WriteLine($" Screenshot guardada: {fullPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al tomar screenshot: {ex.Message}");
            }
        }
    }
}