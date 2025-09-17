using Barber.Application.UserApp.Auth.Services;
using Barber.Application.UserApp.Users.Services;
using Barber.Domain.Users;
using Barber.Infrastructure.Exceptions;
using Barber.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.InlineQueryResults;
using Telegram.Bot.Types.ReplyMarkups;

namespace Barber.Api;

public class UpdateHandler(
    ITelegramBotClient bot,
    ILogger<UpdateHandler> logger,
    AppDbContext context,
    IUserService userService,
    IAuthService authService) : IUpdateHandler
{
    private static readonly InputPollOption[] PollOptions = ["Hello", "World!"];

    public async Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("HandleError: {Exception}", exception);
        // Cooldown in case of network connection error
        if (exception is RequestException)
            await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
    }

    public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await (update switch
        {
            { Message: { } message } => OnMessage(message, cancellationToken),
            { EditedMessage: { } message } => OnMessage(message, cancellationToken),
            { CallbackQuery: { } callbackQuery } => OnCallbackQuery(callbackQuery),
            { InlineQuery: { } inlineQuery } => OnInlineQuery(inlineQuery),
            { ChosenInlineResult: { } chosenInlineResult } => OnChosenInlineResult(chosenInlineResult),
            { Poll: { } poll } => OnPoll(poll),
            { PollAnswer: { } pollAnswer } => OnPollAnswer(pollAnswer),
            _ => UnknownUpdateHandlerAsync(update)
        });
    }

    private async Task OnMessage(Message msg, CancellationToken cancellationToken)
    {
        logger.LogInformation("Receive message type: {MessageType}", msg.Type);


        string deviceId = null;

        Console.WriteLine(msg.Text);

        if (msg.Text != null && msg.Text.StartsWith("/start"))
        {
            var parts = msg.Text.Split(' ');
            deviceId = parts.Length > 1 ? parts[1] : null;

            var existingUser = await userService
                .Get(u => u.TelegramId == msg.From.Id)
                .Include(u => u.UserProfile)
                .FirstOrDefaultAsync(cancellationToken);

            var guestUser = await context.UserDevicees
                .Where(u => u.DeviceId == deviceId && u.Role == UserRole.Guest)
                .Include(ud => ud.Clint)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingUser is null)
            {
                // 1. Guest userni DeviceId orqali topamiz


                if (guestUser != null)
                {
                    if (guestUser.Clint is null)
                    {
                        var newUser = new Clint()
                        {
                            TelegramId = msg.From.Id,
                            TelegramNickname = msg.From.FirstName,
                            UserName = msg.From.Username ?? string.Empty,
                            Role = UserRole.User
                        };

                        context.Clints.Add(newUser);

                        guestUser.Role = UserRole.User;
                        guestUser.Clint = newUser;

                        context.Update(guestUser);
                        await context.SaveChangesAsync(cancellationToken);

                        existingUser = newUser;
                    }
                    else
                    {
                        guestUser.Clint.TelegramId = msg.From.Id;
                        guestUser.Clint.TelegramNickname = msg.From.FirstName;
                        guestUser.Clint.UserName = msg.From.Username ?? guestUser.Clint.UserName;
                        guestUser.Clint.Role = UserRole.User;
                        guestUser.Role = UserRole.User;

                        context.Update(guestUser);
                        await context.SaveChangesAsync(cancellationToken);
                        existingUser = guestUser.Clint;
                    }
                }
                else
                {
                    throw new NotFoundException(
                        "Guest user not found for this device.");
                }
            }
            else
            {
                if (guestUser.ClintId != existingUser.Id)
                {
                    var findUser = await context.Clints.Where(u => u.Id == guestUser.ClintId)
                        .FirstOrDefaultAsync(cancellationToken: cancellationToken);
                    context.Clints.Remove(findUser);
                    var newDevice = new UserDevice
                    {
                        Id = Guid.NewGuid(),
                        ClintId = existingUser.Id,
                        DeviceId = guestUser.DeviceId,
                        DeviceToken = guestUser.DeviceToken,
                        Role = UserRole.User
                    };
                    context.UserDevicees.Add(newDevice);
                    await context.SaveChangesAsync(cancellationToken);
                }
            }
        }

        if (msg.Contact is not null)
        {
            var existingUser = await userService
                .Get(u => u.TelegramId == msg.From.Id)
                .Include(u => u.UserProfile)
                .FirstOrDefaultAsync(cancellationToken);

            Guid? userProfileId = null;
            bool hasProfile = false;

            if (existingUser is not null)
            {
                await context.Clints
                    .Where(u => u.Id == existingUser.Id)
                    .ExecuteUpdateAsync(u =>
                            u.SetProperty(p => p.PhoneNumber, p => msg.Contact.PhoneNumber)
                        , cancellationToken: cancellationToken);
            }

            // 3. Login token yaratamiz
            var token = await authService.LoginByTelegramAsync(existingUser, cancellationToken: cancellationToken);

            if (existingUser.UserProfile is not null)
            {
                userProfileId = existingUser.UserProfile.Id;
                hasProfile = true;
            }

            await bot.SendMessage(
                chatId: msg.Chat.Id,
                text: $"✅ Login successful! Please return to the Tana mobile app to continue.",
                replyMarkup: new InlineKeyboardMarkup(
                    InlineKeyboardButton.WithUrl("🔗 Open Tana App",
                        $"https://taneesh.uz/telegram/?token={token}&hasProfile={hasProfile}&userId={userProfileId}")
                ), cancellationToken: cancellationToken);
        }


        if (msg.Text is not { } messageText)
            return;

        if (messageText.StartsWith("/start"))
        {
            await bot.SendMessage(
                chatId: msg.Chat.Id,
                text: "This is the authentication bot of the Tana mobile app, Please share your contact!",
                replyMarkup: new ReplyKeyboardMarkup(true)
                    .AddButton(KeyboardButton.WithRequestContact("Contact")), cancellationToken: cancellationToken);
        }
    }

    // Process Inline Keyboard callback data
    private async Task OnCallbackQuery(CallbackQuery callbackQuery)
    {
        logger.LogInformation("Received inline keyboard callback from: {CallbackQueryId}", callbackQuery.Id);
        await bot.AnswerCallbackQuery(callbackQuery.Id, $"Received {callbackQuery.Data}");
        await bot.SendMessage(callbackQuery.Message!.Chat, $"Received {callbackQuery.Data}");
    }

    #region Inline Mode

    private async Task OnInlineQuery(InlineQuery inlineQuery)
    {
        logger.LogInformation("Received inline query from: {InlineQueryFromId}", inlineQuery.From.Id);

        InlineQueryResult[] results =
        [ // displayed result
            new InlineQueryResultArticle("1", "Telegram.Bot", new InputTextMessageContent("hello")),
            new InlineQueryResultArticle("2", "is the best", new InputTextMessageContent("world"))
        ];
        await bot.AnswerInlineQuery(inlineQuery.Id, results, cacheTime: 0, isPersonal: true);
    }

    private async Task OnChosenInlineResult(ChosenInlineResult chosenInlineResult)
    {
        logger.LogInformation("Received inline result: {ChosenInlineResultId}", chosenInlineResult.ResultId);
        await bot.SendMessage(chosenInlineResult.From.Id, $"You chose result with Id: {chosenInlineResult.ResultId}");
    }

    #endregion

    private Task OnPoll(Poll poll)
    {
        logger.LogInformation("Received Poll info: {Question}", poll.Question);
        return Task.CompletedTask;
    }

    private async Task OnPollAnswer(PollAnswer pollAnswer)
    {
        var answer = pollAnswer.OptionIds.FirstOrDefault();
        var selectedOption = PollOptions[answer];
        if (pollAnswer.User != null)
            await bot.SendMessage(pollAnswer.User.Id, $"You've chosen: {selectedOption.Text} in poll");
    }

    private Task UnknownUpdateHandlerAsync(Update update)
    {
        logger.LogInformation("Unknown update type: {UpdateType}", update.Type);
        return Task.CompletedTask;
    }
}