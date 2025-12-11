namespace SCBR.Services
{
    public class TransportTrackingV2BRService
    {
        public string getDateFolder()
        {
            string datePath = DateTime.Now.ToString(@"yyyy\\MM\\dd");

            return datePath;
        }

        public void SaveFile(string path, byte[] content, string filename, string IdSite)
        {
            try
            {
                string datePath = DateTime.Now.ToString("yyyy/MM/dd");
                string fullFolderPath = Path.Combine(path, datePath + "\\" + IdSite);
                string filePath = Path.Combine(fullFolderPath, filename);

                if (!Directory.Exists(fullFolderPath))
                {
                    Directory.CreateDirectory(fullFolderPath);
                }

                // Create a new file     
                using (FileStream fs = System.IO.File.Create(filePath))
                {
                    fs.Write(content, 0, content.Length);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
        }
        public static string BuildFullPath(string rootFolder, string relativeFilePath)
        {
            if (string.IsNullOrWhiteSpace(rootFolder))
                throw new ArgumentException("Root folder tidak boleh kosong.", nameof(rootFolder));

            if (string.IsNullOrWhiteSpace(relativeFilePath))
                throw new ArgumentException("Relative file path tidak boleh kosong.", nameof(relativeFilePath));

            // Buang slash berlebih
            var cleanRoot = rootFolder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var cleanRelative = relativeFilePath.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            return Path.Combine(cleanRoot, cleanRelative);
        }


        public static byte[] DownloadFile(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                throw new ArgumentException("Path file tidak boleh kosong.", nameof(fullPath));

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"File tidak ditemukan: {fullPath}", fullPath);

            return File.ReadAllBytes(fullPath);
        }

    }
}
