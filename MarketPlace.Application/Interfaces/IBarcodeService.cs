namespace MarketPlace.Application.Interfaces
{
    public interface IBarcodeService
    {
        string GenerateOrderQRCode(string orderNumber);
    }
}
