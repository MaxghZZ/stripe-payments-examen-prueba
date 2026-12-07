using Stripe.Payments.Platform.U1234567.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace Stripe.Payments.Platform.U1234567.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}