namespace Sharpen.Core.Learning;

public enum ReviewRating
{
    Again,
    Hard,
    Good,
    Easy,
}

/// <summary>Where a flashcard stands in the review deck.</summary>
public sealed record ReviewCardState
{
    public required string CardId { get; init; }
    public required string LessonId { get; init; }
    public DateOnly Due { get; init; }
    public int IntervalDays { get; init; }
    public double Ease { get; init; } = ReviewScheduler.StartingEase;
    public int Repetitions { get; init; }
}

/// <summary>
/// Spaced repetition: a card you remember comes back after longer and longer gaps;
/// one you forget comes back today. A simplified SM-2, the method behind most flashcard apps.
/// </summary>
public static class ReviewScheduler
{
    public const double StartingEase = 2.5;
    public const double MinimumEase = 1.3;
    public const double MaximumEase = 3.0;

    public static ReviewCardState NewCard(string cardId, string lessonId, DateOnly today) =>
        new() { CardId = cardId, LessonId = lessonId, Due = today.AddDays(1) };

    public static ReviewCardState Schedule(ReviewCardState card, ReviewRating rating, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(card);

        return rating switch
        {
            ReviewRating.Again => card with
            {
                Repetitions = 0,
                IntervalDays = 0,
                Ease = Clamp(card.Ease - 0.2),
                Due = today,
            },
            ReviewRating.Hard => Advance(card, today, Math.Max(1, (int)Math.Round(card.IntervalDays * 1.2)), card.Ease - 0.15),
            ReviewRating.Good => Advance(card, today, NextInterval(card, card.Ease), card.Ease),
            ReviewRating.Easy => Advance(card, today, (int)Math.Round(NextInterval(card, card.Ease) * 1.3), card.Ease + 0.15),
            _ => throw new ArgumentOutOfRangeException(nameof(rating), rating, null),
        };
    }

    private static int NextInterval(ReviewCardState card, double ease) => card.Repetitions switch
    {
        0 => 1,
        1 => 3,
        _ => Math.Max(card.IntervalDays + 1, (int)Math.Round(card.IntervalDays * ease)),
    };

    private static ReviewCardState Advance(ReviewCardState card, DateOnly today, int interval, double ease)
    {
        interval = Math.Max(1, interval);
        return card with
        {
            Repetitions = card.Repetitions + 1,
            IntervalDays = interval,
            Ease = Clamp(ease),
            Due = today.AddDays(interval),
        };
    }

    private static double Clamp(double ease) => Math.Clamp(ease, MinimumEase, MaximumEase);
}
