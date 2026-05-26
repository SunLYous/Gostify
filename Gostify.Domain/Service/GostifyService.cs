using System.Text.RegularExpressions;
using Gostify.Common.Utils.Guard;
using Gostify.Domain.Model;
using Gostify.Domain.Repository;
using Gostify.Domain.Service.ObjectTypeClassifier;

namespace Gostify.Domain.Service;

public class GostifyService : IGostifyService
{
    private readonly ITokenTypeClassifier  _tokenTypeClassifier;
    private readonly IValidationRulesRepository  _validationRulesRepository;

    public GostifyService(
        ITokenTypeClassifier tokenTypeClassifier,
        IValidationRulesRepository validationRulesRepository)
    {
        _tokenTypeClassifier = Guard.NotNull(tokenTypeClassifier, nameof(tokenTypeClassifier));
        _validationRulesRepository = Guard.NotNull(validationRulesRepository, nameof(validationRulesRepository));
    }

    public async Task<GostifyServiceResult> ValidateAsync(GostifyTask task)
    {
        Guard.NotNull(task, nameof(task));
        Guard.NotNullOrWhiteSpace(task.GostType, nameof(task.GostType));
        Guard.NotNullOrWhiteSpace(task.Payload, nameof(task.Payload));

        var result = new GostifyServiceResult();
        var errorTokens = 0;
        var totalTokens = 0;

        var lines = task.Payload
            .Replace("\r\n", "\n")
            .Replace("\r", "\n")
            .Split(['\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToList();
        
        foreach (var token in lines)
        {
            totalTokens++;
            var tokenType = await this._tokenTypeClassifier.Classify(token);

            var rule = await this._validationRulesRepository.GetValidationRuleAsync(task.GostType, tokenType);
            var regex = new Regex(rule.RulePattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);

            if (!regex.IsMatch(token))
            {
                errorTokens++;
                result.Errors.Add(token, rule.ErrorMessage);
            }
        }

        if (errorTokens > 0 && totalTokens > 0)
        {
            result.IsValid = false;
            result.ValidPercentage = result.ValidPercentage = (totalTokens - errorTokens) * 100 / totalTokens;

        }

        return result;
    }
}