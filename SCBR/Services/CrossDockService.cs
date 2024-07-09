using QRCoder;
using System.Drawing.Imaging;
using System.Drawing;

namespace SCBR.Services
{
    public class CrossDockService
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

        public byte[] DownloadFile(string path)
        {
            byte[]? fileBytes = null;
            try
            {
                fileBytes = System.IO.File.ReadAllBytes(path);
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return fileBytes;
        }

        public string GenerateQRCode(string NoKoli)
        {
            string value = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(NoKoli))
                {
                    using MemoryStream ms = new();
                    QRCodeGenerator qrCodeGenerate = new();
                    QRCodeData qrCodeData = qrCodeGenerate.CreateQrCode(NoKoli, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new(qrCodeData);
                    using Bitmap qrBitMap = qrCode.GetGraphic(20);
                    qrBitMap.Save(ms, ImageFormat.Png);
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    value = string.Format("data:image/png;base64,{0}", base64);
                }
            }
            catch (Exception ex)
            { 
                value= ex.Message;
            }
            return value;


        }
    }
}
