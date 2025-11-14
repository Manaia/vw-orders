using Microsoft.Extensions.Logging;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.CrossCutting.Factories.Interface;
using VW.Pedidos.CrossCutting.Factory.Interface;
using VW.Pedidos.Language;

namespace VW.Pedidos.CrossCutting.Factory
{
    public sealed class ShippingCalculationFactory : IShippingCalculationFactory
    {
        private readonly ILogger<ShippingCalculationFactory> _logger;
        private readonly Dictionary<ShippingTypes, IShippingCalculationStrategy> _strategies;

        public ShippingCalculationFactory(
            ILogger<ShippingCalculationFactory> logger,
            IEnumerable<IShippingCalculationStrategy> strategies)
        {
            _logger = logger;
            _strategies = strategies.ToDictionary(s => s.ShippingType, s => s);
        }

        public IShippingCalculationStrategy Resolve(ShippingTypes shippingType)
        {
            _logger.LogInformation("Resolving shipping strategy for type {ShippingType}.", shippingType);

            if (!_strategies.TryGetValue(shippingType, out var strategy))
            {
                _logger.LogWarning("No strategy found for {ShippingType}.", shippingType);
                throw new ArgumentException(string.Format(BusinessErrors.NoStrategyFound, shippingType));
            }

            _logger.LogInformation("Strategy {StrategyName} resolved for shipping type {ShippingType}.",
                strategy.GetType().Name, shippingType);

            return strategy;
        }
    }
}