using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ProcessorHost.Examples;

public class MultipleExamplesOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.RequestBody != null && operation.RequestBody.Content.ContainsKey("application/json"))
        {
            operation.RequestBody.Content["application/json"].Examples = new Dictionary<string, OpenApiExample>
            {
                ["Book"] = new OpenApiExample
                {
                    Summary = "Пример книги",
                    Description = "Классический пример книги по ГОСТ",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("Иванов И.И. Теория информации. — М.: Наука, 2010. — 250 с.")
                    }
                },
                ["Article"] = new OpenApiExample
                {
                    Summary = "Пример статьи",
                    Description = "Статья по ГОСТ с журналом",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("Иванов И.И. Методы машинного обучения // Вестник МГУ. Серия 1: Математика. — 2021. — Т. 72, № 4. — С. 55–63.")
                    }
                },
                ["Website"] = new OpenApiExample
                {
                    Summary = "Пример веб-сайта",
                    Description = "Ссылка на веб-сайт с датой обращения",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("Wikipedia. URL: https://ru.wikipedia.org/ (дата обращения: 28.10.2025).")
                    }
                },
                ["CompositeError"] = new OpenApiExample
                {
                    Summary = "Пример композитный, все корректно",
                    Description = "Много разных источников",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("Иванов И.И. Теория информации. — М.: Наука, 2010. — 250 с.\nПетров П.П. История России. — СПб.: Просвещение, 2015. — 320 с.\nИванов И.И. Методы машинного обучения // Вестник МГУ. Серия 1: Математика. — 2021. — Т. 72, № 4. — С. 55–63.\nПетров П.П. Анализ данных в биологии // Биология и химия. — 2018. — Т. 5, № 2. — С. 10–15.\nWikipedia. URL: https://ru.wikipedia.org/ (дата обращения: 28.10.2025).\nOpenAI. URL: https://openai.com/research (дата обращения: 01.01.2025).")
                    }
                },
                ["Composite"] = new OpenApiExample
                {
                    Summary = "Пример композитный, с ошибками",
                    Description = "Много разных источников",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("Иванов  Теория информации. — М.: Наука, 2010. — 250 с.\nПетров П.П. История России. — СПб.: Просвещение, 2015. — 320 с.\nИванов И.И. Методы машинного обучения // Вестник МГУ. Серия 1: Математика. — 2021. — Т. 72,.\nПетров П.П. Анализ данных в биологии // Биология и химия. — 2018. — Т. 5, № 2. — С. 10–15.\nWikipedia. URL: https://ru.wikipedia.org/ (дата обращения: 28.10.2025).\nOpenAI. URL: https://openai.com/research (дата обращения: 01.01.2025).")
                    }
                },
                ["Book incorrect"] = new OpenApiExample
                {
                    Summary = "Пример некорректной книги",
                    Description = "Некорректный источник",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("Петров П История России. — СПб.: Просвещение, 2015. — 32 с.")
                    }
                },
                ["Article incorrect"] = new OpenApiExample
                {
                    Summary = "Пример некорректной статьи",
                    Description = "Некорректный источник",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("И.И. Методы // Вестник МГУ. — 2021. — Т. 72, № 4. — С. 55–63.")
                    }
                },
                ["Website incorrect"] = new OpenApiExample
                {
                    Summary = "Пример некорректного сайта",
                    Description = "Некорректный источник",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("Wikipedia. URL: ru.wikipedia.org (дата обращения: 28.10.2025).")
                    }
                },
                ["Unknown"] = new OpenApiExample
                {
                    Summary = "Пример неклассифицируемого источника",
                    Description = "Некорректный источник",
                    Value = new OpenApiObject
                    {
                        ["gostType"] = new OpenApiString("ГОСТ Р 7.0.5-2008"),
                        ["payload"] = new OpenApiString("источник.")
                    }
                },
            };
        }
    }
}
