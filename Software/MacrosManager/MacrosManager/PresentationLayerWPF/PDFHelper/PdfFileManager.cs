using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PresentationLayerWPF.PDFHelper
{
    public static class PdfFileManager
    {
        public static void OpenPdf(string fileName)
        {
            try
            {
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string resourcesPath = Path.Combine("Resources", fileName);
                string filePath = Path.Combine(appDirectory, resourcesPath);

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"The file {fileName} was not found.", filePath);
                }

                System.Diagnostics.Process.Start(filePath);
            }
            catch (FileNotFoundException ex)
            {
                HandleError(ex, "PDF file not found");
            }
            catch (Exception ex)
            {
                HandleError(ex, "Error opening PDF");
            }
        }

        private static void HandleError(Exception ex, string customMessage)
        {
            MessageBox.Show($"{customMessage}: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}