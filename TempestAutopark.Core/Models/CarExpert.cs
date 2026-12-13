namespace TempestAutopark.Core.Models;

public sealed record CarCandidate(string Vin, string Name, int Year, int Mileage, int Horsepower,
    decimal Price, string BodyType, string FuelType, string Transmission, string Dealership, string City);

public sealed record CarRule(string Description, Func<CarCandidate, decimal, bool> Matches);
public sealed record DrivingScenario(string Title, CarRule Body, CarRule Feature);
public sealed record BuyerPriority(string Title, CarRule Rule);

public readonly record struct RuleResult(string Description, int Weight, int Points)
{
    public bool FullScore => Points == Weight;
}

public sealed record CarRecommendation(CarCandidate Car, int Score, IReadOnlyList<RuleResult> Reasons);

public static class CarExpert
{
    private static readonly CarRule Automatic = new("Для частых остановок — автомат или робот",
        (car, _) => car.Transmission is "Автомат" or "Робот");

    public static IReadOnlyList<DrivingScenario> Scenarios { get; } =
    [
        new("По городу",
            new("Для города — хэтчбек или лифтбек", (car, _) => car.BodyType is "Хэтчбек" or "Лифтбек"),
            Automatic),
        new("Поездки с семьёй",
            new("Для семьи — универсал или кроссовер", (car, _) => car.BodyType is "Универсал" or "Кроссовер"),
            new("Для поездок с багажом — от 130 л. с.", (car, _) => car.Horsepower >= 130)),
        new("Дальние поездки",
            new("Для трассы — седан, универсал или лифтбек",
                (car, _) => car.BodyType is "Седан" or "Универсал" or "Лифтбек"),
            new("Для трассы — от 150 л. с.", (car, _) => car.Horsepower >= 150))
    ];

    public static IReadOnlyList<BuyerPriority> Priorities { get; } =
    [
        new("Сэкономить при покупке", new("Остаётся не менее 20% бюджета",
            (car, budget) => car.Price <= budget * 0.8m)),
        new("Более свежий автомобиль", new("С года выпуска прошло не более 5 лет",
            (car, _) => DateTime.Today.Year - car.Year is >= 0 and <= 5)),
        new("Мощный двигатель", new("Мощность от 200 л. с.", (car, _) => car.Horsepower >= 200))
    ];

    public static List<CarRecommendation> Rank(IEnumerable<CarCandidate> candidates, decimal budget,
        DrivingScenario scenario, BuyerPriority priority)
    {
        RuleResult Evaluate(CarCandidate car, CarRule rule, int weight) =>
            new(rule.Description, weight, rule.Matches(car, budget) ? weight : 0);

        return candidates.Select(car =>
            {
                var body = Evaluate(car, scenario.Body, 35);
                var feature = Evaluate(car, scenario.Feature, 20);
                var preference = Evaluate(car, priority.Rule, 30);
                var mileage = new RuleResult("Пробег: −1 балл за каждые 10 000 км", 15,
                    car.Mileage < 0 ? 0 : Math.Max(0, 15 - car.Mileage / 10_000));
                int score = body.Points + feature.Points + preference.Points + mileage.Points;
                return (car, score, body, feature, preference, mileage);
            })
            .OrderByDescending(x => x.score)
            .ThenBy(x => x.car.Price)
            .ThenBy(x => x.car.Mileage)
            .ThenBy(x => x.car.Vin, StringComparer.Ordinal)
            .Take(5)
            .Select(x => new CarRecommendation(x.car, x.score, [x.body, x.feature, x.preference, x.mileage]))
            .ToList();
    }
}
