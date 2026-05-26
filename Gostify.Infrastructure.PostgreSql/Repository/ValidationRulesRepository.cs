using AutoMapper;
using Gostify.Common.Contracts;
using Gostify.Common.Utils.Guard;
using Gostify.Domain.Model;
using Gostify.Domain.Repository;
using Gostify.Infrastructure.PostgreSql.Defaults;
using Gostify.Infrastructure.PostgreSql.Entity;

namespace Gostify.Infrastructure.PostgreSql.Repository;

public class ValidationRulesRepository : IValidationRulesRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public ValidationRulesRepository(
        AppDbContext context,
        IMapper mapper)
    {
        _context = Guard.NotNull(context, nameof(context));
        _mapper = Guard.NotNull(mapper, nameof(mapper));
    }

    public Task<ValidationRuleModel> GetValidationRuleAsync(string gostType, BibliographyObjectType bibliographyType)
    {
        Guard.NotNullOrWhiteSpace(gostType, nameof(gostType));
        Guard.NotNull(bibliographyType, nameof(bibliographyType));

        var validationRuleEntity = _context.ValidationRules
            .FirstOrDefault(x => 
                x.GostType.ToLower() == gostType.ToLower()
                && x.Type == bibliographyType) ?? ValidationRuleDefaults.NotDefined;

        return Task.FromResult(_mapper.Map<ValidationRuleModel>(validationRuleEntity));
    }

    public async Task CreateValidationRuleAsync(ValidationRuleModel ruleModel)
    {
        Guard.NotNull(ruleModel, nameof(ruleModel));

        var validationRuleEntity = _mapper.Map<ValidationRuleEntity>(ruleModel);
        await _context.ValidationRules.AddAsync(validationRuleEntity);

        await _context.SaveChangesAsync();
    }
}