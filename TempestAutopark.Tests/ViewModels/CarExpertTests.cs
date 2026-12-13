using TempestAutopark.Core.Models;
using TempestAutopark.Core.ViewModels;

namespace TempestAutopark.Tests.ViewModels;

public class CarExpertTests
{
    private static readonly CarCandidate Hatch = new("A", "Хэтчбек", 2020, 9_999, 120, 800_000m,
        "Хэтчбек", "Бензин", "Робот", "Салон", "Москва");
    private static readonly CarCandidate Wagon = Hatch with
    {
        Vin = "B", Name = "Универсал", BodyType = "Универсал", Transmission = "Механика", Horsepower = 150
    };

    [Fact]
    public void Driving_scenario_changes_winner_and_explains_missed_rules()
    {
        var city = CarExpert.Rank([Wagon, Hatch], 1_000_000, CarExpert.Scenarios[0], CarExpert.Priorities[0]);
        Assert.Equal(Hatch, city[0].Car);
        Assert.Equal(100, city[0].Score);
        Assert.Equal(new[] { 0, 0, 30, 15 }, city[1].Reasons.Select(r => r.Points));

        foreach (var scenario in CarExpert.Scenarios.Skip(1))
        {
            var trip = CarExpert.Rank([Hatch, Wagon], 1_000_000, scenario, CarExpert.Priorities[0]);
            Assert.Equal(Wagon, trip[0].Car);
            Assert.Equal(100, trip[0].Score);
            Assert.All(trip, result => Assert.Equal(result.Score, result.Reasons.Sum(r => r.Points)));
        }
    }

    [Fact]
    public void Budget_reserve_age_and_power_use_inclusive_thresholds()
    {
        var newer = Hatch with { Vin = "B", Price = 800_000.01m, Mileage = 150_000,
            Year = DateTime.Today.Year - 5, Horsepower = 200 };
        var older = Hatch with { Year = DateTime.Today.Year - 6, Horsepower = 199 };
        var economy = CarExpert.Rank([older, newer], 1_000_000, CarExpert.Scenarios[0], CarExpert.Priorities[0]);
        Assert.Equal(100, economy[0].Score);
        Assert.Equal(55, economy[1].Score);
        foreach (var priority in CarExpert.Priorities.Skip(1))
        {
            var ranked = CarExpert.Rank([older, newer], 1_000_000, CarExpert.Scenarios[0], priority);
            Assert.Equal(newer, ranked[0].Car);
            Assert.Equal(85, ranked[0].Score);
            Assert.Equal(70, ranked[1].Score);
        }
    }

    [Theory]
    [InlineData(9_999, 15)]
    [InlineData(10_000, 14)]
    [InlineData(53_978, 10)]
    [InlineData(149_999, 1)]
    [InlineData(150_000, 0)]
    [InlineData(320_000, 0)]
    public void Mileage_deducts_one_point_per_full_ten_thousand_km(int mileage, int points)
    {
        var ranked = CarExpert.Rank([Hatch with { Mileage = mileage }], 1_000_000,
            CarExpert.Scenarios[0], CarExpert.Priorities[0]);
        Assert.Equal(85 + points, ranked.Single().Score);
        Assert.Equal(points, ranked.Single().Reasons.Last().Points);
    }

    [Fact]
    public void Top_five_breaks_ties_by_price_mileage_and_vin()
    {
        var cars = new[] { Hatch with { Vin = "F", Price = 750_000 }, Hatch with { Vin = "D" },
            Hatch with { Vin = "B" }, Hatch with { Vin = "C" }, Hatch, Hatch with { Vin = "E", Mileage = 100 } };
        var ranked = CarExpert.Rank(cars, 1_000_000, CarExpert.Scenarios[0], CarExpert.Priorities[0]);
        Assert.Equal(new[] { "F", "E", "A", "B", "C" }, ranked.Select(x => x.Car.Vin));
    }

    [Theory]
    [InlineData("")]
    [InlineData("-1")]
    [InlineData("0")]
    [InlineData("1,50")]
    [InlineData("много")]
    public async Task Invalid_budget_clears_previous_recommendation(string input)
    {
        var vm = new CarExpertViewModel((_, _, _) => Task.FromResult(new List<CarCandidate> { Hatch }));
        await vm.RecommendCommand.ExecuteAsync();
        Assert.Equal(Hatch, vm.Selected?.Car);
        vm.Budget = input;
        await vm.RecommendCommand.ExecuteAsync();
        Assert.Empty(vm.Results);
        Assert.Null(vm.Selected);
        Assert.Contains("Введите бюджет", vm.StatusMessage);
    }

    [Fact]
    public async Task Changed_answers_discard_inflight_results_and_empty_stock_explains_next_step()
    {
        var pending = new TaskCompletionSource<List<CarCandidate>>();
        var vm = new CarExpertViewModel((budget, gear, electric) =>
            gear == "Автомат" && budget == 900_000 && electric ? Task.FromResult(new List<CarCandidate>()) : pending.Task);
        Task first = vm.RecommendCommand.ExecuteAsync();
        vm.Budget = "900\u00a0000";
        vm.Transmission = "Автомат";
        vm.IncludeElectric = true;
        pending.SetResult([Hatch]);
        await first;
        Assert.Null(vm.Selected);
        Assert.Contains("изменились", vm.StatusMessage);
        await vm.RecommendCommand.ExecuteAsync();
        Assert.Empty(vm.Results);
        Assert.Contains("Нет машин", vm.StatusMessage);
    }
}
