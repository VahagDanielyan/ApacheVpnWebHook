using System.Net.Mime;
using ApacheVpnService.Filters;
using ApacheVpnWebHook.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Telegram.Bot.Types;

namespace ApacheVpnService.Controllers;

[ApiController]
[Route("api/telegram")]
public class TelegramWebhookController(
    ILogger<TelegramWebhookController> logger,
    ITelegramUpdateQueue queue)
    : ControllerBase
{
    [HttpPost("webhook")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [TypeFilter(typeof(TelegramTokenValidationFilter))]
    [SwaggerOperation(
        Summary = "Telegram webhook endpoint",
        Description = "Receives updates from Telegram Bot API.")]
    public async Task<IActionResult> Webhook(
        [FromHeader(Name = "X-Telegram-Bot-Api-Secret-Token")]
        [SwaggerParameter(Description = "Secret token for Telegram webhook validation", Required = true)]
        string token,
        [FromBody]
        [SwaggerParameter(Description = "Telegram update object", Required = true)]
        Update update)
    {
        logger.LogInformation(
            "Received Telegram update: Id: {Id}, Type: {UpdateType}",
            update.Id,
            update.Type);

        await queue.QueueAsync(update);

        return Ok();
    }
}