using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using VW.Pedidos.Core.AppSettings;
using VW.Pedidos.Core.AppSettings.Shipping;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.CrossCutting.Factories.Interface;

namespace VW.Pedidos.CrossCutting.Strategies
{
    public sealed class ScheduledShippingStrategy : IShippingCalculationStrategy
    {
        private readonly ILogger<ScheduledShippingStrategy> _logger;
        private readonly ShippingTypeBaseSettings _scheduledShippingSettings;

        public ScheduledShippingStrategy(
            [NotNull] ILogger<ScheduledShippingStrategy> logger,
            [NotNull] ApiSettings settings
        )
        {
            _logger = logger;
            _scheduledShippingSettings = settings.Shipping.Scheduled;
        }

        public ShippingTypes ShippingType => ShippingTypes.Scheduled;

        public decimal Calculate(decimal weight, decimal distance)
        {
            var cost = (weight * _scheduledShippingSettings.WeightMultiplier) 
                + (distance * _scheduledShippingSettings.DistanceMultiplier) 
                + _scheduledShippingSettings.BaseFee;

            _logger.LogInformation(
                "Calculated Scheduled shipping cost: {Cost} (Weight: {Weight}, Distance: {Distance})",
                cost, weight, distance);

            return cost;
        }
    }
}