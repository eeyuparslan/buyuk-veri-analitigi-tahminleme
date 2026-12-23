using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SatisPazarlama_Tahmin.Context;
using SatisPazarlama_Tahmin.Models;

namespace SatisPazarlama_Tahmin.ViewComponents.DashboardViewComponents
{
    public class _DashboardMapComponentPartial : ViewComponent
    {
        private readonly BigDataOrdersDbContext _context;

        public _DashboardMapComponentPartial(BigDataOrdersDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = @"SELECT 
                                    t1.CustomerCountry AS Country,
                                    t1.Total2023,
                                    t2.Total2024,
                                    CAST(
                                        ((t2.Total2024 - t1.Total2023) * 100.0) 
                                        / NULLIF(t1.Total2023, 0)
                                        AS DECIMAL(15,2)
                                    ) AS ChangeRate
                                FROM
                                (
                                    SELECT 
                                        c.CustomerCountry, 
                                        COUNT(*) AS Total2023
                                    FROM dbo.Orders o
                                    INNER JOIN dbo.Customers c 
                                        ON o.CustomerId = c.CustomerId
                                    WHERE o.OrderDate >= '2023-01-01'
                                      AND o.OrderDate <  '2024-01-01'
                                    GROUP BY c.CustomerCountry
                                ) AS t1
                                INNER JOIN
                                (
                                    SELECT 
                                        c.CustomerCountry, 
                                        COUNT(*) AS Total2024
                                    FROM dbo.Orders o
                                    INNER JOIN dbo.Customers c 
                                        ON o.CustomerId = c.CustomerId
                                    WHERE o.OrderDate >= '2024-01-01'
                                      AND o.OrderDate <  '2025-01-01'
                                    GROUP BY c.CustomerCountry
                                ) AS t2
                                    ON t1.CustomerCountry = t2.CustomerCountry;
                                ";

                _context.Database.OpenConnection();
                using (var reader = command.ExecuteReader())
                {
                    var result = new List<CountryReportDto>();
                    while (reader.Read())
                    {
                        var countryname = reader.GetString(0);
                        result.Add(new CountryReportDto
                        {
                            Country = countryname,
                            Total2023 = reader.GetInt32(1),
                            Total2024 = reader.GetInt32(2),
                            ChangeRate = reader.GetDecimal(3),
                            Latitude = CountryCoordinates.GetLat(countryname),
                            Longitude = CountryCoordinates.GetLon(countryname)
                        });
                    }
                    return View(result);

                }
            }
        }
    }
}
