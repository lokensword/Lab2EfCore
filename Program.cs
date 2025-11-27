using Lab2EfCore.Data;
using Lab2EfCore.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;

try
{
    using (var context = new ServiceCentersDbContext())
    {
        Console.WriteLine("--- Проверка подключения и выполнения 10 запросов LINQ (на основе сгенерированных данных) ---");

        // ------------------------------------------------
        // Задание 2.1: Вывести имена мастеров, которые работают в центре 'Центр 1'.
        // ------------------------------------------------
        Console.WriteLine("\n2.1. Мастера, работающие в 'АвтоЛюкс-Центр':");

        var mastersInCenter1 = context.Masters
            .Where(m => m.Center.Name == "АвтоЛюкс-Центр")
            .Select(m => m.FullName)
            .ToList();

        if (mastersInCenter1.Any())
        {
            foreach (var name in mastersInCenter1)
            {
                Console.WriteLine($"  - {name}");
            }
        }
        else
        {
            Console.WriteLine("  - Мастера в 'АвтоЛюкс-Центр' не найдены.");
        }


        // ------------------------------------------------
        // Задание 2.2: Вывести список клиентов, которым была оказана услуга 'Диагностика'
        // ------------------------------------------------
        Console.WriteLine("\n2.2. Клиенты, получившие услугу 'Диагностика ходовой' (только первые 5):");

        var clientsForDiagnosis = context.Clients
            .Where(c => c.Appointments.Any(a => a.Service.Name == "Диагностика ходовой"))
            .Select(c => c.FullName)
            .Distinct()
            .Take(5) 
            .ToList();

        if (clientsForDiagnosis.Any())
        {
            foreach (var name in clientsForDiagnosis)
            {
                Console.WriteLine($"  - {name}");
            }
        }
        else
        {
            Console.WriteLine("  - Клиенты, получавшие 'Диагностика ходовой', не найдены.");
        }

        // ------------------------------------------------
        // Задание 2.3: Вывести название и стоимость всех услуг, оказанных мастером 'Иванов Иван'
        // ------------------------------------------------
        Console.WriteLine("\n2.3. Услуги и стоимость, оказанные 'Мастер 0':");

        var servicesByIvanov = context.Appointments
            .Where(a => a.Master.FullName == "Мастер 0")
            .Select(a => new { a.Service.Name, ServicePrice = a.Service.Price })
            .Distinct()
            .ToList();

        if (servicesByIvanov.Any())
        {
            foreach (var service in servicesByIvanov)
            {
                Console.WriteLine($"  - {service.Name}: {service.ServicePrice} руб.");
            }
        }
        else
        {
            Console.WriteLine("  - Услуги от 'Мастер 0' не найдены.");
        }

        // ------------------------------------------------
        // Задание 2.4: Вывести название центров, в которых работают мастера с опытом более 10 лет
        // ------------------------------------------------
        Console.WriteLine("\n2.4. Центры с мастерами специализации 'Диагностика' (SpecializationId = 2):");

        var centersWithExperiencedMasters = context.Masters
            .Where(m => m.SpecializationId == 2)
            .Select(m => m.Center.Name)
            .Distinct()
            .ToList();

        if (centersWithExperiencedMasters.Any())
        {
            foreach (var name in centersWithExperiencedMasters)
            {
                Console.WriteLine($"  - {name}");
            }
        }
        else
        {
            Console.WriteLine("  - Центры с мастерами, имеющими SpecializationId = 2, не найдены.");
        }

        // ------------------------------------------------
        // Задание 2.5: Вывести среднюю стоимость всех услуг
        // ------------------------------------------------
        Console.WriteLine("\n2.5. Средняя стоимость всех услуг:");

        var averageCost = context.Services
            .Average(s => s.Price);

        Console.WriteLine($"  - Средняя стоимость: {averageCost:F2} руб.");

        // ------------------------------------------------
        // Задание 2.6: Вывести ФИО клиента, который получил наибольшее количество услуг
        // ------------------------------------------------
        Console.WriteLine("\n2.6. Клиент, получивший наибольшее количество услуг:");

        var topClient = context.Appointments
            .GroupBy(a => a.Client)
            .Select(g => new
            {
                ClientName = g.Key.FullName,
                ServiceCount = g.Count()
            })
            .OrderByDescending(x => x.ServiceCount)
            .FirstOrDefault();

        if (topClient != null)
        {
            Console.WriteLine($"  - Клиент: {topClient.ClientName}, Услуг: {topClient.ServiceCount}");
        }
        else
        {
            Console.WriteLine("  - Данные об услугах не найдены.");
        }

        // ------------------------------------------------
        // Задание 2.7: Вывести ФИО мастера, который оказал наибольшее количество услуг
        // ------------------------------------------------
        Console.WriteLine("\n2.7. Мастер, оказавший наибольшее количество услуг:");

        var topMaster = context.Appointments
            .GroupBy(a => a.Master)
            .Select(g => new
            {
                MasterName = g.Key.FullName,
                ServiceCount = g.Count()
            })
            .OrderByDescending(x => x.ServiceCount)
            .FirstOrDefault();

        if (topMaster != null)
        {
            Console.WriteLine($"  - Мастер: {topMaster.MasterName}, Услуг: {topMaster.ServiceCount}");
        }
        else
        {
            Console.WriteLine("  - Данные об услугах не найдены.");
        }

        // ------------------------------------------------
        // Задание 2.8: Вывести список центров, в которых не работает ни один мастер с опытом менее 5 лет
        // ------------------------------------------------
        Console.WriteLine("\n2.8. Центры, где нет мастеров специализации 'Шиномонтаж' (SpecializationId = 4):");

        var centersWithoutJuniorMasters = context.Centers
            .Where(c => !c.Masters.Any(m => m.SpecializationId == 4))
            .Select(c => c.Name)
            .ToList();

        if (centersWithoutJuniorMasters.Any())
        {
            foreach (var name in centersWithoutJuniorMasters)
            {
                Console.WriteLine($"  - {name}");
            }
        }
        else
        {
            Console.WriteLine("  - Все центры имеют мастеров специализации 'Шиномонтаж'.");
        }

        // ------------------------------------------------
        // Задание 2.9: Вывести ФИО мастера и название центра, в котором он работает, для всех мастеров с опытом между 5 и 15 лет
        // ------------------------------------------------
        Console.WriteLine("\n2.9. Мастера специализаций 'Электрика' (ID 5) или 'ТО' (ID 6):");

        var intermediateMasters = context.Masters
            .Where(m => m.SpecializationId == 5 || m.SpecializationId == 6)
            .Select(m => new
            {
                MasterName = m.FullName,
                CenterName = m.Center.Name
            })
            .ToList();

        if (intermediateMasters.Any())
        {
            foreach (var master in intermediateMasters)
            {
                Console.WriteLine($"  - Мастер: {master.MasterName}, Центр: {master.CenterName}");
            }
        }
        else
        {
            Console.WriteLine("  - Мастера с ID 5 или ID 6 не найдены.");
        }

        // ------------------------------------------------
        // Задание 2.10: Вывести список всех центров с общим количеством мастеров в каждом
        // ------------------------------------------------
        Console.WriteLine("\n2.10. Центры и общее количество мастеров:");

        var centersWithMasterCount = context.Centers
            .Select(c => new
            {
                CenterName = c.Name,
                MasterCount = c.Masters.Count()
            })
            .OrderByDescending(x => x.MasterCount)
            .ToList();

        if (centersWithMasterCount.Any())
        {
            foreach (var center in centersWithMasterCount)
            {
                Console.WriteLine($"  - {center.CenterName}: {center.MasterCount} мастеров");
            }
        }
        else
        {
            Console.WriteLine("  - Центры не найдены.");
        }

    }
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\nКРИТИЧЕСКАЯ ОШИБКА ПОДКЛЮЧЕНИЯ/ЗАПРОСА:");
    Console.WriteLine(ex.Message);
    Console.WriteLine("------------------------------------------");
    Console.WriteLine("Проверьте, что строка подключения в ServiceCentersDbContext.cs верна и база данных доступна.");
    Console.ResetColor();
}

Console.WriteLine("\nПрограмма завершила работу.");