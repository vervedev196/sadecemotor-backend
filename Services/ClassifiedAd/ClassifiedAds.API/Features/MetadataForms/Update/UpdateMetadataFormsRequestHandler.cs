using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using MediatR;

namespace ClassifiedAds.API.Features.MetadataForms.Update;

public class UpdateMetadataFormsRequestHandler(IMetadataFormRepository metadataFormRepository, IMapper mapper)
    : IRequestHandler<UpdateMetadataFormsRequest>
{
    public async Task Handle(UpdateMetadataFormsRequest request, CancellationToken cancellationToken)
    {
        var getMetadataFormsSpecifications = new GetMetadataFormsByIdSpecification(request.MetadataFormId);

        var metadataForm = metadataFormRepository.Get(getMetadataFormsSpecifications);

        if (metadataForm == null)
        {
            throw new MetadataFormNotFoundException(ErrorMessages.MetadataFormNotFound);
        }

        var checkMetadataFormForUpdateSpecification =
            new CheckMetadataFormsForUpdateSpecification(request.MetadataFormId, metadataForm.CategoryId,
                request.FormType, request.Label);
        var checkMetadataFormForUpdate = metadataFormRepository.Any(checkMetadataFormForUpdateSpecification);
        if (checkMetadataFormForUpdate)
        {
            throw new MetadataFormLabelDublicateException(ErrorMessages.MetadataFormLabelDuplicate);
        }

        metadataForm.Update(request.Mask, request.MaskType, request.Order, request.Label, request.Placeholder,
            request.FormType, request.ControlType, request.MultipleSelection, request.Required, request.Filterable,
            request.ValidationRules);
        await metadataFormRepository.SaveAsync(cancellationToken);
    }
}