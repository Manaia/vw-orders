using VW.Pedidos.Core.AppSettings.Shipping;

namespace VW.Pedidos.Core.AppSettings
{
    public class ApiSettings
    {
        public required string ApplicationName { get; set; }
        public required ShippingSettings Shipping { get; set; }
    }
}