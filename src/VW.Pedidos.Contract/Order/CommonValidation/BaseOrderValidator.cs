using System.Linq.Expressions;
using FluentValidation;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.Language;

namespace VW.Pedidos.Contract.Order.CommonValidation
{
    public abstract class BaseOrderValidator<T> : AbstractValidator<T>
    {
        protected void RuleForOrderId(Expression<Func<T, Guid>> selector)
        {
            RuleFor(selector)
                .NotEmpty()
                .WithMessage(string.Format(ValidationErrors.RequiredField, "{PropertyName}"));
        }

        protected void RuleForClientId(Expression<Func<T, Guid>> selector)
        {
            RuleFor(selector)
                .NotEmpty()
                .WithMessage(string.Format(ValidationErrors.RequiredField, "{PropertyName}"));
        }

        protected void RuleForShippingType(Expression<Func<T, ShippingTypes>> selector)
        {
            RuleFor(selector)
                .IsInEnum()
                .WithMessage(string.Format(ValidationErrors.InvalidField, "{PropertyName}"));
        }

        protected void RuleForWeight(Expression<Func<T, decimal>> selector)
        {
            RuleFor(selector)
                .GreaterThan(0m)
                .WithMessage(string.Format(ValidationErrors.MustBeGreaterThen, "{PropertyName}", 0));
        }

        protected void RuleForDistanceInKilometers(Expression<Func<T, decimal>> selector)
        {
            RuleFor(selector)
                .GreaterThan(0m)
                .WithMessage(string.Format(ValidationErrors.MustBeGreaterThen, "{PropertyName}", 0));
        }
    }
}