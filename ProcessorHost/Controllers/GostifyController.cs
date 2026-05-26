using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using Gostify.Common.Utils.Guard;
using Gostify.Common.Utils.Pdf;
using Gostify.Domain.Model;
using Gostify.Domain.Service;
using iText.Kernel.Pdf.Canvas.Parser;
using Microsoft.AspNetCore.Mvc;
using ProcessorHost.Dto;
using ProcessorHost.Examples;
using Swashbuckle.AspNetCore.Filters;

namespace ProcessorHost.Controllers;

[ApiController]
[Route("/bibliography")]
public class GostifyController : ControllerBase
{
    private readonly ILogger<GostifyController> _logger;
    private readonly IGostifyService _gostifyService;
    private readonly IMapper _mapper;

    public GostifyController(ILogger<GostifyController> logger, IGostifyService gostifyService, IMapper mapper)
    {
        _logger = logger;
        _gostifyService = gostifyService;
        _mapper = mapper;
    }

    [HttpPost("validate")]
    public async Task<ActionResult<ValidateResponse>> Validate(
        [FromBody, NotNull] ValidateRequest request)
    {
        try
        {
            Guard.NotNull(request, nameof(request));
            this._logger.LogInformation($"Recieved validation request: {request}");

            var task = this._mapper.Map<GostifyTask>(request);

            var result = await _gostifyService.ValidateAsync(task);

            var response = this._mapper.Map<ValidateResponse>(result);
            this._logger.LogInformation($"Recieved validation response: {response}");

            return this.Ok(response);
        }
        catch (Exception ex)
        {
            this._logger.LogError(
                ex, 
                "An error occured while validating task: {request}",
                request);
            return BadRequest();
        }
    }
    
    [HttpPost("pdf")]
    public async Task<IActionResult> UploadPdf(IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("File not provided");
        }

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);

        var pdfBytes = ms.ToArray();

        var text = DocumentExtractor.ExtractTextFromFile(pdfBytes, file.FileName);
        var response = await _gostifyService.ValidateAsync(
            new GostifyTask
            {
                GostType = "ГОСТ Р 7.0.5-2008",
                Payload = text,
            });

        return Ok(response);
    }
}