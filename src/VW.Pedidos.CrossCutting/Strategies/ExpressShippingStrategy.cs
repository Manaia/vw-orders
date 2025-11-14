using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using VW.Pedidos.Core.AppSettings;
using VW.Pedidos.Core.AppSettings.Shipping;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.CrossCutting.Factories.Interface;

namespace VW.Pedidos.CrossCutting.Strategies
{
    public sealed class ExpressShippingStrategy : IShippingCalculationStrategy
    {
        private readonly ILogger<ExpressShippingStrategy> _logger;
        private readonly ShippingTypeBaseSettings _expressShippingSettings;

        public ExpressShippingStrategy(
            [NotNull] ILogger<ExpressShippingStrategy> logger, 
            [NotNull] ApiSettings settings
        )
        {
            _logger = logger;
            _expressShippingSettings = settings.Shipping.Express;
        }

        public ShippingTypes ShippingType => ShippingTypes.Express;

        public decimal Calculate(decimal weight, decimal distance)
        {
            var cost = (weight * _expressShippingSettings.WeightMultiplier) 
                + (distance * _expressShippingSettings.DistanceMultiplier) 
                + _expressShippingSettings.BaseFee;

            _logger.LogInformation(
                "Calculated Express shipping cost: {Cost} (Weight: {Weight}, Distance: {Distance})",
                cost, weight, distance);

            return cost;
        }
    }
}