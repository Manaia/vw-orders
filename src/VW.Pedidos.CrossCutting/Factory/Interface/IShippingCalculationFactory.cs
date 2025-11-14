using VW.Pedidos.Core.Enums;
using VW.Pedidos.CrossCutting.Factories.Interface;

namespace VW.Pedidos.CrossCutting.Factory.Interface
{
    public interface IShippingCalculationFactory
    {
        IShippingCalculationStrategy Resolve(ShippingTypes type);
    }
}