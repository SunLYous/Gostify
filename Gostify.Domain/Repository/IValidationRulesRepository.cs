using Gostify.Common.Contracts;
using Gostify.Domain.Model;

namespace Gostify.Domain.Repository;

public interface IValidationRulesRepository
{
    public Task<ValidationRuleModel> GetValidationRuleAsync(string gostType, BibliographyObjectType bibliographyType);
    public Task CreateValidationRuleAsync(ValidationRuleModel ruleModel);
}