using MarketPlace.Application.Interfaces;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace MarketPlace.Infrastructure.Repositories
{
    public class BarcodeService : IBarcodeService
    {
        private readonly string _qrCodePath;

        public BarcodeService()
        {
            // ✅ Hard-code the path
            _qrCodePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "qrcodes");

            if (!Directory.Exists(_qrCodePath))
                Directory.CreateDirectory(_qrCodePath);
        }

        public string GenerateOrderQRCode(string orderNumber)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(orderNumber, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new QRCode(qrCodeData);
            using var qrCodeImage = qrCode.GetGraphic(20);

            var fileName = $"{orderNumber}.png";
            var filePath = Path.Combine(_qrCodePath, fileName);

            qrCodeImage.Save(filePath, ImageFormat.Png);

            return $"/qrcodes/{fileName}";
        }
    }
}