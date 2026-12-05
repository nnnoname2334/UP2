using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP2
{
    public static class ImageHelper
    {
        private const string PlaceholderUri = "pack://application:,,,/Images/picture.png";
        private const string PhotoFolder = "Images";
        private const double MaxWidth = 300;
        private const double MaxHeight = 200;

        // Фото по пути из базы; если фото нет или файл не найден, возвращаем заглушку
        public static BitmapImage Load(string relativePath)
        {
            if (!string.IsNullOrWhiteSpace(relativePath))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

                if (File.Exists(fullPath))
                {
                    try
                    {
                        return LoadFromFile(fullPath);
                    }
                    catch (Exception)
                    {
                        // Повреждённый файл: показываем заглушку
                    }
                }
            }

            return new BitmapImage(new Uri(PlaceholderUri));
        }

        public static BitmapImage LoadFromFile(string fullPath)
        {
            var image = new BitmapImage();
            image.BeginInit();

            // OnLoad читает файл сразу и не блокирует его: фото потом можно заменить или удалить
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = 300;
            image.UriSource = new Uri(fullPath);
            image.EndInit();
            image.Freeze();
            return image;
        }

        // Уменьшает фото до размера не больше 300x200 с сохранением пропорций,
        // сохраняет в папку Images рядом с приложением и возвращает путь для базы
        public static string SaveResized(string sourcePath)
        {
            BitmapFrame frame;

            using (FileStream stream = File.OpenRead(sourcePath))
            {
                frame = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }

            double scale = Math.Min(
                Math.Min(MaxWidth / frame.PixelWidth, MaxHeight / frame.PixelHeight),
                1.0);

            BitmapSource result = frame;

            if (scale < 1.0)
            {
                result = new TransformedBitmap(frame, new ScaleTransform(scale, scale));
            }

            var encoder = new JpegBitmapEncoder { QualityLevel = 90 };
            encoder.Frames.Add(BitmapFrame.Create(result));

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PhotoFolder);
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString("N") + ".jpg";

            using (FileStream output = File.Create(Path.Combine(folder, fileName)))
            {
                encoder.Save(output);
            }

            return PhotoFolder + "/" + fileName;
        }

        public static void DeletePhoto(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }

            try
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception)
            {
                // Файл занят или недоступен: он останется на диске, на работу приложения это не влияет
            }
        }
    }
}