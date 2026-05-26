using System.Text.RegularExpressions;
using Gostify.Common.Contracts;
using Gostify.Common.Utils.Guard;

namespace Gostify.Domain.Service.ObjectTypeClassifier;

public class DumbTokenTypeClassifier : ITokenTypeClassifier
{
    public Task<BibliographyObjectType> Classify(string token)
    {
        Guard.NotNullOrWhiteSpace(token, nameof(token));

        if (Regex.IsMatch(token, @".*URL:.*\(дата обращения:\s*\d{2}\.\d{2}\.\d{4}\)", RegexOptions.IgnoreCase) ||
            Regex.IsMatch(token, @"\[Электронный ресурс\]", RegexOptions.IgnoreCase))
        {
            return Task.FromResult(BibliographyObjectType.Website);
        }

        if (Regex.IsMatch(token, @"//.+\d{4}\..*№\s?\d+", RegexOptions.IgnoreCase))
        {
            return Task.FromResult(BibliographyObjectType.Article);
        }

        if (Regex.IsMatch(token, @"—\s[А-ЯЁA-Z][^:]+:\s[^,]+,\s\d{4}\.\s—\s\d+\sс\.", RegexOptions.IgnoreCase))
        {
            return Task.FromResult(BibliographyObjectType.Book);
        }

        return Task.FromResult(BibliographyObjectType.Unknown);
    }
}