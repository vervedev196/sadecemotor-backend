using System.Security.Claims;
using Content.API.Constants;
using SadeceMotor.Shared.Constants;

namespace Content.API.Extensions;

public static class PolicyExtensions
{
    public static IServiceCollection AddPolicies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyConstants.CanReadAcademy, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AcademyRead));
            options.AddPolicy(PolicyConstants.CanCreateAcademy, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AcademyCreate));
            options.AddPolicy(PolicyConstants.CanUpdateAcademy, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AcademyUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteAcademy, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AcademyDelete));
            
            options.AddPolicy(PolicyConstants.CanReadBlog, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.BlogRead));
            options.AddPolicy(PolicyConstants.CanCreateBlog, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.BlogCreate));
            options.AddPolicy(PolicyConstants.CanUpdateBlog, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.BlogUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteBlog, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.BlogDelete));
            
            options.AddPolicy(PolicyConstants.CanReadAuthor, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AuthorRead));
            options.AddPolicy(PolicyConstants.CanCreateAuthor, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AuthorCreate));
            options.AddPolicy(PolicyConstants.CanUpdateAuthor, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AuthorUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteAuthor, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AuthorDelete));

            options.AddPolicy(PolicyConstants.CanReadFaq, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.FaqRead));
            options.AddPolicy(PolicyConstants.CanCreateFaq, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.FaqCreate));
            options.AddPolicy(PolicyConstants.CanUpdateFaq, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.FaqUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteFaq, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.FaqDelete));
            
            options.AddPolicy(PolicyConstants.CanReadAgreements, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AgreementsRead));
            options.AddPolicy(PolicyConstants.CanCreateAgreements, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AgreementsCreate));
            options.AddPolicy(PolicyConstants.CanUpdateAgreements, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AgreementsUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteAgreements, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.AgreementsDelete));
            
            options.AddPolicy(PolicyConstants.CanReadContentPage, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ContentPageRead));
            options.AddPolicy(PolicyConstants.CanCreateContentPage, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ContentPageCreate));
            options.AddPolicy(PolicyConstants.CanUpdateContentPage, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ContentPageUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteContentPage, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ContentPageDelete));
            
            options.AddPolicy(PolicyConstants.CanReadSlider, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.SliderRead));
            options.AddPolicy(PolicyConstants.CanCreateSlider, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.SliderCreate));
            options.AddPolicy(PolicyConstants.CanUpdateSlider, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.SliderUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteSlider, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.SliderDelete));
            
            options.AddPolicy(PolicyConstants.CanReadContactForm, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ContactFormRead));
            options.AddPolicy(PolicyConstants.CanCreateContactForm, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ContactFormCreate));
            options.AddPolicy(PolicyConstants.CanUpdateContactForm, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ContactFormUpdate));
            options.AddPolicy(PolicyConstants.CanDeleteContactForm, policy => policy.RequireClaim(ClaimTypes.AuthorizationDecision, ClaimConstants.ContactFormDelete));
            
        });

        return serviceCollection;
    }
}