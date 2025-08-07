using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdComplaints;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.Conversations;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.Messages;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisonRatings;
using LinqKit;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Contracts.Identity.Accounts;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Consumer.Consumers.Accounts;

public class ClearClassifiedAdDataConsumer( //TODO: Bu isim anlaşılır değil, daha açıklayıcı bir isim verilebilir.
    IClassifiedAdRepository classifiedAdRepository,
    IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository,
    IFavoriteClassifiedAdRepository favoriteClassifiedAdRepository,
    IClassifiedAdComplaintRepository classifiedAdComplaintRepository,
    IMotorcycleComparisonRatingRepository motorcycleComparisonRepository,
    IClassifiedAdMediaRepository classifiedAdMediaRepository,
    IMetadataRepository metadataRepository,
    IConversationRepository conversationRepository,
    IMessageRepository messageRepository,
    IBus bus) : IConsumer<AccountDeletedEvent>
{
    public async Task Consume(ConsumeContext<AccountDeletedEvent> context)
    {
        var getClassifiedAdByCustomerIdSpecification = new GetClassifiedAdByCustomerIdSpecification(context.Message.AccountId, "AdAcceleratePackages", "Media", "Metadata");
        var accountClassifiedAds = classifiedAdRepository.GetAll(getClassifiedAdByCustomerIdSpecification).ToList();

        accountClassifiedAds?.ForEach(classifiedAd =>
        {
            classifiedAd.Delete(context.Message.DeletedBy);
            classifiedAd.ChangeStatus(ClassifiedAdStatusType.Deleted, "ACCOUNT_DELETED", context.Message.DeletedBy);
            classifiedAdRepository.Update(classifiedAd);

            classifiedAd.AdAcceleratePackages?.ForEach(package =>
            {
                package.Delete(context.Message.DeletedBy);
                classifiedAdAcceleratePackageRepository.Update(package);
            });

            classifiedAd.Media?.ForEach(media =>
            {
                media.Delete(context.Message.DeletedBy);
                classifiedAdMediaRepository.Update(media);
            });

            classifiedAd.Metadata?.ForEach(metadata =>
            {
                metadata.Delete(context.Message.DeletedBy);
                metadataRepository.Update(metadata);
            });
        });
        var getAllFavoriteClassifiedAdByClassifiedAdCustomerIdSpecification = new GetAllFavoriteClassifiedAdByClassifiedAdCustomerIdSpecification(context.Message.AccountId);
        var favoriteClassifiedAds = favoriteClassifiedAdRepository.GetAll(getAllFavoriteClassifiedAdByClassifiedAdCustomerIdSpecification);

        favoriteClassifiedAds?.ForEach(favorite =>
        {
            favorite.Delete(context.Message.DeletedBy);
            favoriteClassifiedAdRepository.Update(favorite);
        });
        
        var getClassifiedAdComplaintsByCustomerIdSpecification = new GetClassifiedAdComplaintsByCustomerIdSpecification(context.Message.AccountId);
        var complaints = classifiedAdComplaintRepository.GetAll(getClassifiedAdComplaintsByCustomerIdSpecification);

        complaints?.ForEach(complaint =>
        {
            complaint.Delete(context.Message.DeletedBy);
            classifiedAdComplaintRepository.Update(complaint);
        });

        var getAllComparisonRatingByAccountIdSpecification = new GetAllComparisonRatingByAccountIdSpecification(context.Message.AccountId);
        var comparisons = motorcycleComparisonRepository.GetAll(getAllComparisonRatingByAccountIdSpecification);

        comparisons?.ForEach(comparison =>
        {
            comparison.Delete(context.Message.DeletedBy);
            motorcycleComparisonRepository.Update(comparison);
        });

        var getAllConversationsByAccountIdSpecification = new GetAllConversationsByAccountIdSpecification(context.Message.AccountId);
        var conversations = conversationRepository.GetAll(getAllConversationsByAccountIdSpecification);

        conversations?.ForEach(conversation =>
        {
            conversation.Delete(context.Message.DeletedBy);
            conversationRepository.Update(conversation);
        });

        var getAllMessagesByAccountIdSpecification = new GetAllMessagesByAccountIdSpecification(context.Message.AccountId);
        var messages = messageRepository.GetAll(getAllMessagesByAccountIdSpecification);

        messages?.ForEach(message =>
        {
            message.Delete(context.Message.DeletedBy);
            messageRepository.Update(message);
        });

        await classifiedAdRepository.SaveAsync();

        if (accountClassifiedAds != null)
            await Parallel.ForEachAsync(accountClassifiedAds,
                async (classifiedAd, cancellationToken) => { await bus.Publish(new ClassifiedAdRemovedEvent(NotificationType.ClassifiedAdRemoved,classifiedAd.ClassifiedAdId, classifiedAd.CustomerId), cancellationToken); }
            );
    }
}

public class AccountDeletedConsumerDefinition : ConsumerDefinition<ClearClassifiedAdDataConsumer>
{
    public AccountDeletedConsumerDefinition()
    {
        EndpointName = "account_deleted_classified_ad";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ClearClassifiedAdDataConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}