namespace VW.Pedidos.Core.AppSettings.Shipping
{
    public sealed class ShippingTypeBaseSettings
    {
        public required decimal WeightMultiplier { get; set; }
        public required decimal DistanceMultiplier { get; set; }
        public required decimal BaseFee { get; set; }
    }
}
