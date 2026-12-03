using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace UP2
{
    public static class ImageHelper
    {
        private const string PlaceholderUri = "pack://application:,,,/Images/picture.png";

        public static BitmapImage Load(string relativePath)
        {
            if (!string.IsNullOrWhiteSpace(relativePath))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

                if (File.Exists(fullPath))
                {
                    try
                    {
                        return CreateFromFile(fullPath);
                    }
                    catch (Exception)
                    {
                        // Повреждённый файл: показываем заглушку
                    }
                }
            }

            return new BitmapImage(new Uri(PlaceholderUri));
        }

        private static BitmapImage CreateFromFile(string fullPath)
        {
            var image = new BitmapImage();
            image.BeginInit();

            // OnLoad читает файл сразу и не блокирует его: фото потом можно будет заменить или удалить
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = 300;
            image.UriSource = new Uri(fullPath);
            image.EndInit();
            image.Freeze();
            return image;
        }
    }
}