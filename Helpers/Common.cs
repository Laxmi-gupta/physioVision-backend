using Microsoft.AspNetCore.Mvc;

namespace PhysioVisionAPI.Helpers
{
    public class Common
    {
        public static void WriteLog( string message, ControllerBase  controller, IWebHostEnvironment  env)
        {
            try
            {
                 string pageName = "";
                if (controller != null)
                {
                    pageName = $"{controller.ControllerContext.ActionDescriptor.ControllerName}/" +
                               $"{controller.ControllerContext.ActionDescriptor.ActionName}";
                }

                string folderPath = Path.Combine(env.ContentRootPath, "Log");
                string filePath = Path.Combine(folderPath, $"{DateTime.Now:yyyy-MM-dd}.txt");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                if (!File.Exists(filePath))
                    File.Create(filePath).Dispose();

                string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {pageName} | {message}";
                File.AppendAllText(filePath, logLine + Environment.NewLine);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

    }
}
