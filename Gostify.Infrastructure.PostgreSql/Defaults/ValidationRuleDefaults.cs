using Gostify.Common.Contracts;
using Gostify.Infrastructure.PostgreSql.Entity;

namespace Gostify.Infrastructure.PostgreSql.Defaults;

public static class ValidationRuleDefaults
{
    public static readonly ValidationRuleEntity NotDefined = new ()
    {
        GostType = string.Empty,
        Type = BibliographyObjectType.Unknown,
        RulePattern = "a^",
        ErrorMessage = "Не удалось классифицировать источник как \"Интернет ресурс\", \"Книга\" или \"Статья\".",
    };
}