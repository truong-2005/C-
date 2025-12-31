using System.Drawing;
using System.IO;

namespace Example13.Data
{
    public static class AssetService
    {
        private static readonly string ImageFolder = "images";

        public static Image Load(string fileName)
        {
            string path = Path.Combine(ImageFolder, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Không tìm thấy file hình: {path}");

            return Image.FromFile(path);
        }

        public static Image LoadIntro()
        {
            return Properties.Resources.intro;
        }

    }
}
