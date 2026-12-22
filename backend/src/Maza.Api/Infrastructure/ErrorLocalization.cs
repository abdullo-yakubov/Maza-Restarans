namespace Maza.Api.Infrastructure;

// Maps known error codes to RU/TJ/EN messages so ProblemDetails responses speak the caller's
// language. Codes without a translation fall back to the original (English) exception message.
public static class ErrorLocalization
{
    private static readonly Dictionary<string, (string Ru, string Tj, string En)> Messages = new()
    {
        ["auth.otp.rate_limited"] = ("Слишком много попыток. Попробуйте позже.", "Хатоҳои зиёд. Баъдтар кӯшиш кунед.", "Too many attempts. Try again later."),
        ["auth.otp.invalid_code"] = ("Неверный код подтверждения.", "Коди тасдиқ нодуруст.", "Invalid confirmation code."),
        ["auth.otp.expired"] = ("Код подтверждения истёк.", "Муҳлати коди тасдиқ гузашт.", "Confirmation code has expired."),
        ["auth.otp.too_many_attempts"] = ("Слишком много попыток ввода кода.", "Шуморо кӯшишҳои зиёд карданд.", "Too many code attempts."),
        ["auth.token.invalid"] = ("Недействительный токен.", "Токени нодуруст.", "Invalid token."),
        ["auth.token.expired"] = ("Срок действия токена истёк.", "Муҳлати токен гузашт.", "Token has expired."),
        ["auth.token.revoked"] = ("Токен отозван.", "Токен бекор карда шуд.", "Token has been revoked."),
        ["auth.oauth.not_implemented"] = ("Этот способ входа пока не поддерживается.", "Ин усули воридшавӣ ҳанӯз дастгирӣ намешавад.", "This sign-in method is not supported yet."),
        ["auth.oauth.invalid_token"] = ("Недействительный токен авторизации.", "Токени авторизация нодуруст.", "Invalid authorization token."),
        ["user.not_found"] = ("Пользователь не найден.", "Корбар ёфт нашуд.", "User not found."),
        ["media.validation_failed"] = ("Файл не прошёл проверку.", "Файл санҳишро нагузашт.", "The file failed validation."),
        ["review.not_found"] = ("Отзыв не найден.", "Шарҳ ёфт нашуд.", "Review not found."),
        ["review.forbidden"] = ("Недостаточно прав для этого действия.", "Барои ин амал ҳуқуқ кофӣ нест.", "You do not have permission to do this."),
        ["review.venue_not_found"] = ("Заведение не найдено.", "Муассиса ёфт нашуд.", "Venue not found."),
        ["review.already_reviewed"] = ("Вы уже оставили отзыв на это заведение.", "Шумо аллакай ба ин муассиса шарҳ гузоштаед.", "You have already reviewed this venue."),
        ["review.manager_cannot_review"] = ("Менеджер заведения не может оставлять отзыв.", "Менеджери муассиса шарҳ гузошта наметавонад.", "A venue manager cannot leave a review."),
        ["review.edit_window_expired"] = ("Время редактирования отзыва истекло.", "Муҳлати таҳрири шарҳ гузашт.", "The review edit window has expired."),
        ["review.invalid_media"] = ("Недопустимый медиафайл для отзыва.", "Файли медиа барои шарҳ нодуруст аст.", "Invalid media for this review."),
        ["booking.venue_not_found"] = ("Заведение не найдено.", "Муассиса ёфт нашуд.", "Venue not found."),
        ["booking.not_found"] = ("Бронирование не найдено.", "Захиракунӣ ёфт нашуд.", "Booking not found."),
        ["booking.slot_unavailable"] = ("Выбранное время уже занято.", "Вақти интихобшуда банд аст.", "The selected time is no longer available."),
        ["booking.date_blocked"] = ("Эта дата недоступна для бронирования.", "Ин сана барои захиракунӣ дастнорас аст.", "This date is blocked for booking."),
        ["booking.invalid_transition"] = ("Недопустимое изменение статуса бронирования.", "Тағйири статуси захиракунӣ иҷозат дода намешавад.", "Invalid booking status transition."),
        ["banquet.venue_not_found"] = ("Заведение не найдено.", "Муассиса ёфт нашуд.", "Venue not found."),
        ["banquet.not_found"] = ("Заявка на банкет не найдена.", "Дархости тойхона ёфт нашуд.", "Banquet request not found."),
        ["banquet.invalid_transition"] = ("Недопустимое изменение статуса заявки.", "Тағйири статуси дархост иҷозат дода намешавад.", "Invalid banquet request status transition."),
        ["order.venue_not_found"] = ("Заведение не найдено.", "Муассиса ёфт нашуд.", "Venue not found."),
        ["order.empty"] = ("Заказ не может быть пустым.", "Фармоиш холӣ буда наметавонад.", "The order cannot be empty."),
        ["order.invalid_menu_item"] = ("Недопустимая позиция меню.", "Позицияи менюи нодуруст.", "Invalid menu item."),
        ["manage.forbidden"] = ("Недостаточно прав для управления этим заведением.", "Барои идораи ин муассиса ҳуқуқ кофӣ нест.", "You do not have permission to manage this venue."),
        ["admin.not_found"] = ("Запись не найдена.", "Сабт ёфт нашуд.", "Record not found."),
        ["server.error"] = ("Произошла непредвиденная ошибка.", "Хатои ногузашта рух дод.", "An unexpected error occurred."),
    };

    public static string Resolve(string code, string? acceptLanguage, string fallback)
    {
        if (!Messages.TryGetValue(code, out var translations))
        {
            return fallback;
        }

        return ParseLocale(acceptLanguage) switch
        {
            "tj" => translations.Tj,
            "en" => translations.En,
            _ => translations.Ru,
        };
    }

    private static string ParseLocale(string? acceptLanguage)
    {
        if (string.IsNullOrWhiteSpace(acceptLanguage))
        {
            return "ru";
        }

        var primary = acceptLanguage.Split(',')[0].Split(';')[0].Trim().ToLowerInvariant();
        if (primary.StartsWith("tg") || primary.StartsWith("tj"))
        {
            return "tj";
        }

        if (primary.StartsWith("en"))
        {
            return "en";
        }

        return "ru";
    }
}
