using Gostify.Common.Contracts;
using Gostify.Infrastructure.PostgreSql.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gostify.Infrastructure.PostgreSql.Mappings;

public class ValidationRuleEntityConfiguration : IEntityTypeConfiguration<ValidationRuleEntity>
{
    public void Configure(EntityTypeBuilder<ValidationRuleEntity> builder)
    {
        builder.ToTable("validation_rules");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.RulePattern)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(e => e.ErrorMessage)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(e => e.Type)
            .HasDatabaseName("IX_ValidationRuleEntitys_Type");

        builder.HasData(
            new ValidationRuleEntity
            {
                Id = 1,
                Type = BibliographyObjectType.Article,
                RulePattern = @"^\s*([А-ЯЁ][а-яё]+\s+[А-ЯЁ]\.[А-ЯЁ]\.)\s+([^/]+)\s*//\s*([^.—]+(?:\.[^.—]+)*)\.\s*—\s*(\d{4})\.\s*—\s*Т\.\s*(\d+),\s*№\s*(\d+)\.\s*—\s*С\.\s*(\d+)[—–](\d+)\.\s*$",
                GostType = "ГОСТ Р 7.0.5-2008",
                ErrorMessage = "Статья должна быть оформлена: Фамилия И., Название статьи. Журнал, Год, Том: Страницы."
            },
            new ValidationRuleEntity
            {
                Id = 2,
                Type = BibliographyObjectType.Book,
                RulePattern = @"^[А-ЯЁA-Z][а-яёa-z]+\s([А-ЯЁA-Z]\.){1,2}\s.+?\.\s—\s.+?:\s.+?,\s\d{4}\.\s—\s\d+\sс\.$",
                GostType = "ГОСТ Р 7.0.5-2008",
                ErrorMessage = "Книга должна быть оформлена: Фамилия И., Название. Город: Издательство, Год."
            },
            new ValidationRuleEntity
            {
                Id = 3,
                Type = BibliographyObjectType.Website,
                RulePattern = @"^\s*([^.]*)\.\s*URL:\s*(https?://[^\s\)]+)\s*\(дата обращения:\s*(\d{2}\.\d{2}\.\d{4})\)\.\s*$",
                GostType = "ГОСТ Р 7.0.5-2008",
                ErrorMessage = "Интернет-ресурс должен быть оформлен: Автор. Название. Режим доступа: URL, дата обращения."
            }
        );
    }
}