using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.IO;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    static void Main()
    {
        string inputFolder = @"C:\Images\Input";
        string outputFolder = @"C:\Images\Thumbnails";

        if (!Directory.Exists(outputFolder))
            Directory.CreateDirectory(outputFolder);

        string[] imageFiles = Directory.GetFiles(inputFolder, "*.*");

        Parallel.ForEach(imageFiles, (imagePath) =>
        {
            try
            {
                string fileName = Path.GetFileName(imagePath);
                string outputPath = Path.Combine(outputFolder, fileName);

                using (Image image = Image.Load(imagePath))
                {
                    image.Mutate(x => x.Resize(150, 0));
                    image.Save(outputPath);
                }

                Console.WriteLine($"Processed: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        });

        Console.WriteLine("\n✅ All thumbnails created successfully!");
    }
}
