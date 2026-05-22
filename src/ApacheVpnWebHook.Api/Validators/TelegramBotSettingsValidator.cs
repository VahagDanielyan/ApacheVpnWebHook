using ApacheVpnService.Configurations;
using FluentValidation;

namespace ApacheVpnService.Validators;

public class TelegramBotSettingsValidator : AbstractValidator<TelegramBotSettings>
{
    public TelegramBotSettingsValidator()
    {
        RuleFor(x => x.BotToken)
            .NotEmpty();

        RuleFor(x => x.SecretToken)
            .NotEmpty();
    }
}