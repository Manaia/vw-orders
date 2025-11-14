using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using VW.Pedidos.Core.AppSettings;
using VW.Pedidos.Core.AppSettings.Shipping;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.CrossCutting.Factories.Interface;

namespace VW.Pedidos.CrossCutting.Strategies
{
    public sealed class StandardShippingStrategy : IShippingCalculationStrategy
    {
        private readonly ILogger<StandardShippingStrategy> _logger;
        private readonly ShippingTypeBaseSettings _standardShippingSettings;

        public StandardShippingStrategy(
            [NotNull] ILogger<StandardShippingStrategy> logger,
            [NotNull] ApiSettings settings
        )
        {
            _logger = logger;
            _standardShippingSettings = settings.Shipping.Standard;
        }

        public ShippingTypes ShippingType => ShippingTypes.Standard;

        public decimal Calculate(decimal weight, decimal distance)
        {
            var cost = (weight * _standardShippingSettings.WeightMultiplier)
                + (distance * _standardShippingSettings.DistanceMultiplier)
                + _standardShippingSettings.BaseFee;

            _logger.LogInformation(
                "Calculated Standard shipping cost: {Cost} (Weight: {Weight}, Distance: {Distance})",
                cost, weight, distance);

            return cost;
        }
    }
}