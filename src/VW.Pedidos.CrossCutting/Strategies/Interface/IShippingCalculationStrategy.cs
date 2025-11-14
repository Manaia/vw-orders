using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.CrossCutting.Factories.Interface
{
    public interface IShippingCalculationStrategy
    {
        ShippingTypes ShippingType { get; }

        decimal Calculate(decimal weigth, decimal distance);
    }
}