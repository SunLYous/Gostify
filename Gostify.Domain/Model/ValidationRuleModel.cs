using Gostify.Common.Contracts;

namespace Gostify.Domain.Model;

public class ValidationRuleModel
{
    public int Id { get; set; }

    public BibliographyObjectType Type { get; set; }

    public string GostType { get; set; } = string.Empty;

    public string RulePattern { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;
}