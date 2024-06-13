using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PresentationLayerWPF.PDFHelper
{
    public static class OpenPdfFile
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
                MessageBox.Show($"PDF file not found: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
