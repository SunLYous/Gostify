using System.ComponentModel;
using AutoMapper;
using Gostify.Common.Utils.Pdf;
using Gostify.Domain.Model;
using Gostify.Domain.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProcessorHost.Dto;

namespace ProcessorHost.Pages;

public class IndexModel : PageModel
{
    private readonly IGostifyService _gostifyService;
    private readonly IMapper _mapper;

    public IndexModel(IGostifyService gostifyService, IMapper mapper)
    {
        _gostifyService = gostifyService;
        _mapper = mapper;
    }

    [DisplayName("Список литературы")]
    [BindProperty]
    public string? InputText { get; set; }

    [BindProperty]
    public IFormFile? PdfFile { get; set; }

    public ValidateResponse? Result { get; set; }

    public async Task<IActionResult> OnPost()
    {
        string? payload = InputText;
        
        if (string.IsNullOrWhiteSpace(payload) && PdfFile == null)
        {
            Result = new ValidateResponse
            {
                Errors = new Dictionary<string, string>(),
            };
            
            Result.Errors.Add("InputText", "Пожалуйста, введите список литературы или загрузите файл.");
            return Page();
        }

        if (PdfFile != null)
        {
            using var ms = new MemoryStream();
            await PdfFile.CopyToAsync(ms);

            var pdfBytes = ms.ToArray();

            payload = DocumentExtractor.ExtractTextFromFile(pdfBytes, PdfFile.FileName);
        }

        var task = new GostifyTask
        {
            GostType = "ГОСТ Р 7.0.5-2008",
            Payload = payload,
        };

        var result = await _gostifyService.ValidateAsync(task);

        var response = _mapper.Map<ValidateResponse>(result);

        if (response != null)
        {
            Result = response;
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Ошибка при обращении к API");
        }

        return Page();
    }
}