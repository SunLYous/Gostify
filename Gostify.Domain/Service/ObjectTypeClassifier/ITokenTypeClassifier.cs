using Gostify.Common.Contracts;

namespace Gostify.Domain.Service.ObjectTypeClassifier;

public interface ITokenTypeClassifier
{
    public Task<BibliographyObjectType> Classify(string token);
}