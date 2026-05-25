using TempestAutopark.Core.Data;

namespace TempestAutopark.Tests.Data;

public class DatabaseErrorMessagesTests
{
    [Fact]
    public void Delete_message_for_employee_sales_fk_is_friendly()
    {
        var exception = new InvalidOperationException(
            "Cannot delete or update a parent row: a foreign key constraint fails (`tempest_autopark`.`sales`, CONSTRAINT `fk_sales_employees` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`id`))");

        string message = DatabaseErrorMessages.ForDelete("Сотрудники", exception);

        Assert.Equal("Нельзя удалить сотрудника: он указан в продажах. Сначала удалите или переназначьте эти продажи.", message);
        Assert.DoesNotContain("foreign key", message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("CONSTRAINT", message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Delete_message_for_supplier_with_cars_is_friendly()
    {
        var exception = new InvalidOperationException(
            "Cannot delete or update a parent row: a foreign key constraint fails (`tempest_autopark`.`cars`, CONSTRAINT `fk_cars_suppliers` FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`id`))");

        string message = DatabaseErrorMessages.ForDelete("Поставщики", exception);

        Assert.Equal("Нельзя удалить поставщика: к нему привязаны автомобили.", message);
    }

    [Fact]
    public void Save_message_for_missing_fk_is_friendly()
    {
        var exception = new InvalidOperationException(
            "Cannot add or update a child row: a foreign key constraint fails");

        string message = DatabaseErrorMessages.ForSave(exception);

        Assert.Equal("Не удалось сохранить: проверьте связанные поля. Выбранная связанная запись не найдена.", message);
    }
}
