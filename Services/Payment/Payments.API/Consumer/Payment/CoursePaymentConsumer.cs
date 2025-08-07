using System.Net;
using MassTransit;
using Newtonsoft.Json;
using Payments.Data.Relational.Interfaces;
using Payments.Data.Relational.Specifications.Payments;
using SadeceMotor.Shared.Contracts.Payment;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Services;

namespace Payments.API.Consumer.Payment;

public class CoursePaymentConsumer(IContentApiServiceClient contentApiServiceClient, IPaymentRepository paymentRepository) : IConsumer<PaymentCompletedEvent>
{
    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        if (context.Message.TransactionType != TransactionType.Course)
        {
            return;
        }
        
        var paymentSpecification = new GetPaymentByIdSpecification(context.Message.PaymentId, "Cart");
        var payment = paymentRepository.Get(paymentSpecification);
        
        var response = await contentApiServiceClient.ActivateCourseAccountAsync(payment.CustomerId, payment.Cart.ModuleItemId, payment.PaymentId);
        
        if (response.HttpStatus != HttpStatusCode.OK)
        {
            var responseJson = JsonConvert.SerializeObject(response);
            throw new Exception($"Course payment activation failed, {responseJson}");
        }
    }
}

public class CoursePaymentConsumerDefinition : ConsumerDefinition<CoursePaymentConsumer>
{
    public CoursePaymentConsumerDefinition()
    {
        EndpointName = "course_payment_activation";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<CoursePaymentConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(300)));
    }
}