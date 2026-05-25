using MySqlConnector;

namespace TempestAutopark.Core.Data;

public static class DatabaseErrorMessages
{
    public static string ForLoad(Exception exception)
    {
        if (IsConnectionProblem(exception))
        {
            return "Не удалось подключиться к MySQL. Проверьте, что Docker запущен и контейнер доступен на localhost:3307.";
        }

        return "Не удалось загрузить данные. Проверьте подключение к базе.";
    }

    public static string ForSave(Exception exception)
    {
        string message = exception.Message;

        if (Contains(message, "Cannot add or update a child row") || Contains(message, "foreign key constraint fails"))
        {
            return "Не удалось сохранить: проверьте связанные поля. Выбранная связанная запись не найдена.";
        }

        if (Contains(message, "Duplicate entry"))
        {
            return "Не удалось сохранить: такая запись уже существует.";
        }

        if (IsConnectionProblem(exception))
        {
            return "Не удалось сохранить: нет подключения к MySQL.";
        }

        return "Не удалось сохранить запись. Проверьте заполненные поля.";
    }

    public static string ForDelete(string title, Exception exception)
    {
        string message = exception.Message;

        if (Contains(message, "fk_sales_employees"))
        {
            return "Нельзя удалить сотрудника: он указан в продажах. Сначала удалите или переназначьте эти продажи.";
        }

        if (Contains(message, "fk_sales_customers"))
        {
            return "Нельзя удалить клиента: по нему уже есть продажи.";
        }

        if (Contains(message, "fk_cars_suppliers"))
        {
            return "Нельзя удалить поставщика: к нему привязаны автомобили.";
        }

        if (Contains(message, "fk_cars_dealerships") ||
            Contains(message, "fk_employees_dealerships") ||
            Contains(message, "fk_expenses_dealerships"))
        {
            return "Нельзя удалить автосалон: к нему привязаны автомобили, сотрудники или расходы.";
        }

        if (Contains(message, "fk_models_brands"))
        {
            return "Нельзя удалить бренд: у него есть модели автомобилей.";
        }

        if (Contains(message, "foreign key constraint fails") ||
            Contains(message, "Cannot delete or update a parent row"))
        {
            return $"Нельзя удалить запись из раздела «{title}»: она используется в связанных данных.";
        }

        if (IsConnectionProblem(exception))
        {
            return "Не удалось удалить: нет подключения к MySQL.";
        }

        return "Не удалось удалить запись. Обновите таблицу и попробуйте еще раз.";
    }

    private static bool IsConnectionProblem(Exception exception)
    {
        return exception is MySqlException mysqlException &&
            (mysqlException.Number is 0 or 1042 or 1045);
    }

    private static bool Contains(string value, string expected)
    {
        return value.Contains(expected, StringComparison.OrdinalIgnoreCase);
    }
}
