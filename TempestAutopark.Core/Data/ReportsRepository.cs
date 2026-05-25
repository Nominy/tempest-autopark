using System.Data;
using TempestAutopark.Core.Models;

namespace TempestAutopark.Core.Data;

public sealed class ReportsRepository : RepositoryBase
{
    public ReportsRepository(MySqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<List<ReportTable>> GetReportsAsync()
    {
        return new List<ReportTable>
        {
            new()
            {
                Title = "Стоимость склада",
                Data = await QueryTableAsync("""
                    SELECT d.city AS Город, d.name AS Автосалон, COUNT(c.id) AS Авто,
                           SUM(c.price) AS `Стоимость склада`
                    FROM dealerships d
                    LEFT JOIN cars c ON c.dealership_id = d.id AND c.status = 'В наличии'
                    GROUP BY d.id, d.city, d.name
                    ORDER BY `Стоимость склада` DESC
                    """, Empty())
            },
            new()
            {
                Title = "Авто по автосалонам",
                Data = await QueryTableAsync("""
                    SELECT d.name AS Автосалон, c.status AS Статус, COUNT(*) AS Количество
                    FROM cars c
                    JOIN dealerships d ON c.dealership_id = d.id
                    GROUP BY d.name, c.status
                    ORDER BY d.name, c.status
                    """, Empty())
            },
            new()
            {
                Title = "Продажи по сотрудникам",
                Data = await QueryTableAsync("""
                    SELECT e.full_name AS Сотрудник, e.position AS Должность,
                           COUNT(s.id) AS Продажи, COALESCE(SUM(s.sale_price), 0) AS Выручка
                    FROM employees e
                    LEFT JOIN sales s ON s.employee_id = e.id
                    GROUP BY e.id, e.full_name, e.position
                    ORDER BY `Выручка` DESC
                    """, Empty())
            },
            new()
            {
                Title = "Эффективность поставщиков",
                Data = await QueryTableAsync("""
                    SELECT sp.name AS Поставщик, sp.country AS Страна, COUNT(c.id) AS Машины,
                           SUM(CASE WHEN c.status = 'Продан' THEN 1 ELSE 0 END) AS Продано,
                           ROUND(AVG(sp.rating), 2) AS Рейтинг
                    FROM suppliers sp
                    LEFT JOIN cars c ON c.supplier_id = sp.id
                    GROUP BY sp.id, sp.name, sp.country
                    ORDER BY `Продано` DESC, `Машины` DESC
                    """, Empty())
            },
            new()
            {
                Title = "Фонд зарплат",
                Data = await QueryTableAsync("""
                    SELECT d.name AS Автосалон, COUNT(e.id) AS Сотрудники,
                           SUM(e.salary) AS `Фонд зарплат`, ROUND(AVG(e.salary), 2) AS `Средняя зарплата`
                    FROM dealerships d
                    LEFT JOIN employees e ON e.dealership_id = d.id
                    GROUP BY d.id, d.name
                    ORDER BY `Фонд зарплат` DESC
                    """, Empty())
            },
            new()
            {
                Title = "Прибыль по проданным авто",
                Data = await QueryTableAsync("""
                    SELECT s.id AS Продажа, c.vin AS VIN, CONCAT(b.name, ' ', m.name) AS Авто,
                           c.purchase_price AS Закупка, s.sale_price AS Продажа_руб,
                           (s.sale_price - c.purchase_price) AS Прибыль
                    FROM sales s
                    JOIN cars c ON s.car_id = c.id
                    JOIN models m ON c.model_id = m.id
                    JOIN brands b ON m.brand_id = b.id
                    ORDER BY `Прибыль` DESC
                    """, Empty())
            }
        };
    }

    private static Dictionary<string, object?> Empty() => new();
}
