namespace VW.Pedidos.Core.AppSettings.Shipping
{
    public sealed class ShippingSettings
    {
        public ShippingTypeBaseSettings Standard { get; set; }
        public ShippingTypeBaseSettings Express { get; set; }
        public ShippingTypeBaseSettings Scheduled { get; set; }
    }
}