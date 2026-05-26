using System.Text;
using System.Text.RegularExpressions;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Gostify.Common.Utils.Pdf;

public static class DocumentExtractor
{
    public static string ExtractTextFromFile(byte[] fileBytes, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        
        return extension switch
        {
            ".pdf" => ExtractFromPdf(fileBytes),
            ".docx" => ExtractFromDocx(fileBytes),
            ".doc" => ExtractFromDocx(fileBytes),
            ".txt" => ExtractFromTxt(fileBytes),
            _ => throw new NotSupportedException($"Формат файла {extension} не поддерживается")
        };
    }

    public static string ExtractFromPdf(byte[] pdfBytes)
    {
        var sb = new StringBuilder();
        bool bibliographyFound = false;
        bool shouldStop = false;
        int consecutiveNonBibliographyLines = 0;
        const int MAX_NON_BIBLIOGRAPHY_LINES = 5;

        var startKeywords = new[]
        {
            "СПИСОК ЛИТЕРАТУРЫ",
            "ЛИТЕРАТУРА",
            "БИБЛИОГРАФИЧЕСКИЙ СПИСОК",
            "REFERENCES",
            "BIBLIOGRAPHY",
            "СПИСОК ИСПОЛЬЗОВАННЫХ ИСТОЧНИКОВ",
            "СПИСОК ИСПОЛЬЗОВАННОЙ ЛИТЕРАТУРЫ",
            "ИСТОЧНИКИ"
        };

        var endKeywords = new[]
        {
            "ПРИЛОЖЕНИЕ",
            "APPENDIX",
            "ЗАКЛЮЧЕНИЕ",
            "CONCLUSION",
            "РЕЗЮМЕ",
            "SUMMARY",
            "ОГЛАВЛЕНИЕ",
            "CONTENTS",
            "КОНЕЦ ДОКУМЕНТА"
        };

        using var pdfReader = new PdfReader(new MemoryStream(pdfBytes));
        using var pdfDoc = new PdfDocument(pdfReader);

        for (int pageNum = 1; pageNum <= pdfDoc.GetNumberOfPages(); pageNum++)
        {
            if (shouldStop) break;

            var page = pdfDoc.GetPage(pageNum);
            ITextExtractionStrategy strategy = new LocationTextExtractionStrategy();
            string pageText = PdfTextExtractor.GetTextFromPage(page, strategy);
            string pageTextUpper = pageText.ToUpperInvariant();

            if (!bibliographyFound)
            {
                foreach (var keyword in startKeywords)
                {
                    string keywordUpper = keyword.ToUpperInvariant();
                    if (pageTextUpper.Contains(keywordUpper))
                    {
                        bibliographyFound = true;
                        consecutiveNonBibliographyLines = 0;
                        int keywordIndex = pageTextUpper.IndexOf(keywordUpper);
                        string textFromKeyword = pageText.Substring(keywordIndex);
                        var filteredLines = FilterBibliographyLines(textFromKeyword);
                        if (filteredLines.Any())
                        {
                            sb.AppendLine(string.Join(Environment.NewLine, filteredLines));
                        }

                        bool endsOnSamePage = CheckIfEndsOnSamePage(
                            textFromKeyword.ToUpperInvariant(),
                            endKeywords,
                            keywordUpper
                        );

                        if (endsOnSamePage)
                        {
                            shouldStop = true;
                        }
                        break;
                    }
                }
            }
            else
            {
                bool newSectionStarts = CheckIfStartsWithEndKeyword(pageTextUpper, endKeywords);

                if (newSectionStarts)
                {
                    shouldStop = true;
                }
                else
                {
                    foreach (var endKeyword in endKeywords)
                    {
                        if (pageTextUpper.Contains(endKeyword.ToUpperInvariant()))
                        {
                            int endKeywordPos = pageTextUpper.IndexOf(endKeyword.ToUpperInvariant());
                            if (endKeywordPos < 200)
                            {
                                string textBeforeEnd = pageText.Substring(0, endKeywordPos);
                                var filteredLines = FilterBibliographyLines(textBeforeEnd);
                                if (filteredLines.Any())
                                {
                                    sb.AppendLine(string.Join(Environment.NewLine, filteredLines));
                                }
                                shouldStop = true;
                                break;
                            }
                        }
                    }

                    if (!shouldStop)
                    {
                        var filteredLines = FilterBibliographyLines(pageText);

                        if (filteredLines.Any())
                        {
                            consecutiveNonBibliographyLines = 0;
                            sb.AppendLine(string.Join(Environment.NewLine, filteredLines));
                        }
                        else
                        {
                            consecutiveNonBibliographyLines++;

                            if (consecutiveNonBibliographyLines >= MAX_NON_BIBLIOGRAPHY_LINES)
                            {
                                shouldStop = true;
                            }
                        }
                    }
                }
            }

            if (bibliographyFound && !shouldStop && sb.Length > 0)
            {
                sb.AppendLine();
            }
        }

        return sb.ToString().Trim();
    }

    public static string ExtractFromDocx(byte[] docxBytes)
    {
        var sb = new StringBuilder();
        bool bibliographyFound = false;
        bool shouldStop = false;
        int consecutiveNonBibliographyLines = 0;
        const int MAX_NON_BIBLIOGRAPHY_LINES = 5;

        var startKeywords = new[]
        {
            "СПИСОК ЛИТЕРАТУРЫ",
            "ЛИТЕРАТУРА",
            "БИБЛИОГРАФИЧЕСКИЙ СПИСОК",
            "REFERENCES",
            "BIBLIOGRAPHY",
            "СПИСОК ИСПОЛЬЗОВАННЫХ ИСТОЧНИКОВ",
            "СПИСОК ИСПОЛЬЗОВАННОЙ ЛИТЕРАТУРЫ",
            "ИСТОЧНИКИ"
        };

        var endKeywords = new[]
        {
            "ПРИЛОЖЕНИЕ",
            "APPENDIX",
            "ЗАКЛЮЧЕНИЕ",
            "CONCLUSION",
            "РЕЗЮМЕ",
            "SUMMARY",
            "ОГЛАВЛЕНИЕ",
            "CONTENTS",
            "КОНЕЦ ДОКУМЕНТА"
        };

        using var stream = new MemoryStream(docxBytes);
        using var wordDoc = WordprocessingDocument.Open(stream, false);
        
        var body = wordDoc.MainDocumentPart?.Document.Body;
        if (body == null) return string.Empty;

        foreach (var paragraph in body.Elements<Paragraph>())
        {
            if (shouldStop) break;

            var paragraphText = GetTextFromParagraph(paragraph);
            if (string.IsNullOrWhiteSpace(paragraphText)) continue;

            string paragraphTextUpper = paragraphText.ToUpperInvariant();

            if (!bibliographyFound)
            {
                foreach (var keyword in startKeywords)
                {
                    string keywordUpper = keyword.ToUpperInvariant();
                    if (paragraphTextUpper.Contains(keywordUpper))
                    {
                        bibliographyFound = true;
                        consecutiveNonBibliographyLines = 0;
                        
                        int keywordIndex = paragraphTextUpper.IndexOf(keywordUpper);
                        string textFromKeyword = paragraphText.Substring(keywordIndex);
                        
                        if (IsBibliographyLine(textFromKeyword.Trim()))
                        {
                            sb.AppendLine(textFromKeyword.Trim());
                        }
                        break;
                    }
                }
            }
            else
            {
                bool newSectionStarts = false;
                foreach (var endKeyword in endKeywords)
                {
                    if (paragraphTextUpper.StartsWith(endKeyword.ToUpperInvariant()))
                    {
                        newSectionStarts = true;
                        break;
                    }
                }

                if (newSectionStarts)
                {
                    shouldStop = true;
                }
                else
                {
                    if (IsBibliographyLine(paragraphText.Trim()))
                    {
                        consecutiveNonBibliographyLines = 0;
                        sb.AppendLine(paragraphText.Trim());
                    }
                    else
                    {
                        consecutiveNonBibliographyLines++;

                        if (consecutiveNonBibliographyLines >= MAX_NON_BIBLIOGRAPHY_LINES)
                        {
                            shouldStop = true;
                        }
                    }
                }
            }
        }

        return sb.ToString().Trim();
    }

    public static string ExtractFromTxt(byte[] txtBytes)
    {
        var sb = new StringBuilder();
        bool bibliographyFound = false;
        bool shouldStop = false;
        int consecutiveNonBibliographyLines = 0;
        const int MAX_NON_BIBLIOGRAPHY_LINES = 5;

        var startKeywords = new[]
        {
            "СПИСОК ЛИТЕРАТУРЫ",
            "ЛИТЕРАТУРА",
            "БИБЛИОГРАФИЧЕСКИЙ СПИСОК",
            "REFERENCES",
            "BIBLIOGRAPHY",
            "СПИСОК ИСПОЛЬЗОВАННЫХ ИСТОЧНИКОВ",
            "СПИСОК ИСПОЛЬЗОВАННОЙ ЛИТЕРАТУРЫ",
            "ИСТОЧНИКИ"
        };

        var endKeywords = new[]
        {
            "ПРИЛОЖЕНИЕ",
            "APPENDIX",
            "ЗАКЛЮЧЕНИЕ",
            "CONCLUSION",
            "РЕЗЮМЕ",
            "SUMMARY",
            "ОГЛАВЛЕНИЕ",
            "CONTENTS",
            "КОНЕЦ ДОКУМЕНТА"
        };

        string text = Encoding.UTF8.GetString(txtBytes);
        var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            if (shouldStop) break;

            string trimmedLine = line.Trim();
            if (string.IsNullOrWhiteSpace(trimmedLine)) continue;

            string lineUpper = trimmedLine.ToUpperInvariant();

            if (!bibliographyFound)
            {
                foreach (var keyword in startKeywords)
                {
                    string keywordUpper = keyword.ToUpperInvariant();
                    if (lineUpper.Contains(keywordUpper))
                    {
                        bibliographyFound = true;
                        consecutiveNonBibliographyLines = 0;
                        
                        int keywordIndex = lineUpper.IndexOf(keywordUpper);
                        string textFromKeyword = trimmedLine.Substring(keywordIndex);
                        
                        if (IsBibliographyLine(textFromKeyword.Trim()))
                        {
                            sb.AppendLine(textFromKeyword.Trim());
                        }
                        break;
                    }
                }
            }
            else
            {
                bool newSectionStarts = false;
                foreach (var endKeyword in endKeywords)
                {
                    if (lineUpper.StartsWith(endKeyword.ToUpperInvariant()))
                    {
                        newSectionStarts = true;
                        break;
                    }
                }

                if (newSectionStarts)
                {
                    shouldStop = true;
                }
                else
                {
                    if (IsBibliographyLine(trimmedLine))
                    {
                        consecutiveNonBibliographyLines = 0;
                        sb.AppendLine(trimmedLine);
                    }
                    else
                    {
                        consecutiveNonBibliographyLines++;

                        if (consecutiveNonBibliographyLines >= MAX_NON_BIBLIOGRAPHY_LINES)
                        {
                            shouldStop = true;
                        }
                    }
                }
            }
        }

        return sb.ToString().Trim();
    }

    private static string GetTextFromParagraph(Paragraph paragraph)
    {
        var sb = new StringBuilder();
        foreach (var run in paragraph.Elements<Run>())
        {
            var textElements = run.Elements<Text>();
            foreach (var text in textElements)
            {
                sb.Append(text.Text);
            }
        }
        return sb.ToString();
    }

    private static List<string> FilterBibliographyLines(string text)
    {
        var lines = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        var result = new List<string>();

        foreach (var line in lines)
        {
            string trimmedLine = line.Trim();

            if (string.IsNullOrWhiteSpace(trimmedLine))
                continue;

            if (IsBibliographyLine(trimmedLine))
            {
                result.Add(trimmedLine);
            }
        }

        return result;
    }

    private static bool IsBibliographyLine(string line)
    {
        if (line.Length < 20)
            return false;

        string lineUpper = line.ToUpperInvariant();

        if (IsSectionHeader(lineUpper))
            return false;

        if (Regex.IsMatch(line, @"^[А-ЯЁ][а-яё]+\s+[А-ЯЁ]\.[А-ЯЁ]\.", RegexOptions.Multiline))
            return true;

        if (Regex.IsMatch(line, @"^[A-Z][a-z]+\s+[A-Z]\.[A-Z]\.", RegexOptions.Multiline))
            return true;

        if (Regex.IsMatch(line, @"^[А-ЯЁA-Z][а-яёa-z]+\s+[А-ЯЁA-Z]\.[А-ЯЁA-Z]\.\s*,\s*[А-ЯЁA-Z]",
                RegexOptions.Multiline))
            return true;

        if (line.Contains("[") && line.Contains("]"))
            return true;

        if (Regex.IsMatch(line, @"\b(19|20)\d{2}\b"))
            return true;

        if (Regex.IsMatch(lineUpper, @"(ИЗД\-ВО|ИЗДАТЕЛЬСТВО|ПУБЛИШЕР|ПРЕСС|PRESS|PUBLISHING)",
                RegexOptions.IgnoreCase))
            return true;

        if (Regex.IsMatch(line, @"\b\d+\s*(с\.|стр\.|p\.|pp\.|С\.|СТР\.|P\.|PP\.)\b", RegexOptions.IgnoreCase))
            return true;

        if (Regex.IsMatch(line, @"ISBN|ISSN", RegexOptions.IgnoreCase))
            return true;

        if (line.Contains("\"") || line.Contains("//"))
            return true;

        if (Regex.IsMatch(line, @"https?://|www\.", RegexOptions.IgnoreCase))
            return true;

        if (Regex.IsMatch(line, @"№\s*\d+.*[СсCc]\s*\.?\s*\d+", RegexOptions.IgnoreCase))
            return true;

        if (Regex.IsMatch(lineUpper, @"ДИС\.|ДИССЕРТАЦИЯ|THESIS|DISS\."))
            return true;

        if (Regex.IsMatch(lineUpper, @"ЭЛЕКТРОННЫЙ РЕСУРС|ЭЛ\. РЕСУРС"))
            return true;

        if (Regex.IsMatch(lineUpper, @"АВТОРЕФЕРАТ|АВТОРЕФ\."))
            return true;

        if (Regex.IsMatch(line, @"пат\.|Пат\.|ГОСТ|GOST|стандарт", RegexOptions.IgnoreCase))
            return true;

        if ((line.Count(c => c == ';') >= 2) || (line.Count(c => c == ':') >= 1))
            return true;

        if (Regex.IsMatch(line, @"^\d+[\.\)]\s+"))
            return true;

        var commonBibliographyWords = new[]
        {
            "ред.", "под ред.", "сост.", "пер.", "перевод",
            "т.", "том", "вып.", "выпуск", "изд.", "издание",
            "г.", "год", "с.", "стр.", "ст.", "кн.", "книга",
            "ч.", "часть", "разд.", "раздел", "гл.", "глава",
            "докл.", "доклад", "тез.", "тезисы", "конф.", "конференция"
        };

        foreach (var word in commonBibliographyWords)
        {
            if (lineUpper.Contains(word.ToUpper()))
                return true;
        }

        return false;
    }

    private static bool IsSectionHeader(string lineUpper)
    {
        var sectionHeaders = new[]
        {
            "СОДЕРЖАНИЕ",
            "ОГЛАВЛЕНИЕ",
            "CONTENTS",
            "ВВЕДЕНИЕ",
            "INTRODUCTION",
            "ГЛАВА",
            "CHAPTER",
            "РАЗДЕЛ",
            "SECTION",
            "ПАРАГРАФ",
            "PARAGRAPH",
            "ЗАКЛЮЧЕНИЕ",
            "CONCLUSION",
            "ВЫВОДЫ",
            "SUMMARY",
            "РЕЗЮМЕ",
            "ПРИЛОЖЕНИЕ",
            "APPENDIX",
            "ЛИТЕРАТУРА",
            "БИБЛИОГРАФИЯ",
            "REFERENCES"
        };

        foreach (var header in sectionHeaders)
        {
            if (lineUpper.StartsWith(header) || lineUpper.Contains(" " + header + " "))
                return true;
        }

        if (lineUpper == lineUpper.ToUpperInvariant() && lineUpper.Length < 50 && lineUpper.Split(' ').Length < 5)
            return true;

        return false;
    }

    private static bool CheckIfStartsWithEndKeyword(string textUpper, string[] endKeywords)
    {
        foreach (var keyword in endKeywords)
        {
            if (textUpper.StartsWith(keyword.ToUpperInvariant()) ||
                textUpper.Contains("\n" + keyword.ToUpperInvariant()))
            {
                return true;
            }
        }

        return false;
    }

    private static bool CheckIfEndsOnSamePage(string textUpper, string[] endKeywords, string startKeyword)
    {
        int startKeywordPos = textUpper.IndexOf(startKeyword);
        if (startKeywordPos < 0) return false;

        foreach (var endKeyword in endKeywords)
        {
            int endKeywordPos = textUpper.IndexOf(endKeyword.ToUpperInvariant(), startKeywordPos + startKeyword.Length);
            if (endKeywordPos > startKeywordPos && endKeywordPos - startKeywordPos < 2000)
            {
                return true;
            }
        }

        return false;
    }
}