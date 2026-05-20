using Microsoft.EntityFrameworkCore;
using FitnessClubNewCRM.Data;
using FitnessClubNewCRM.Services;
using FitnessClubNewCRM.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FitnessClubContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IFitnessService, FitnessService>();

builder.Services.AddRazorPages();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FitnessClubContext>();
    db.Database.Migrate();

    if (!db.Trainers.Any())
    {
        Console.WriteLine("--- НАЧАЛО ИНИЦИАЛИЗАЦИИ БАЗЫ ДАННЫХ ---");

        // 1. Добавляем тренеров
        var trainers = new List<Trainer>
        {
            new Trainer { FullName = "Морозова Анна", Specialization = "Йога, Стретчинг", Phone = "+79001112233" },
            new Trainer { FullName = "Коваленко Ирина", Specialization = "Пилатес, Боди-балет", Phone = "+79002223344" },
            new Trainer { FullName = "Громов Олег", Specialization = "Силовая (тренажеры)", Phone = "+79003334455" },
            new Trainer { FullName = "Тихонова Мария", Specialization = "Функциональный тренинг", Phone = "+79004445566" },
            new Trainer { FullName = "Белов Дмитрий", Specialization = "CrossFit, TRX", Phone = "+79005556677" },
            new Trainer { FullName = "Новикова Екатерина", Specialization = "Zumba, Танцы", Phone = "+79006667788" },
            new Trainer { FullName = "Королёв Сергей", Specialization = "Бокс, Кикбоксинг", Phone = "+79007778899" },
            new Trainer { FullName = "Соболева Алина", Specialization = "Body Pump, HIIT", Phone = "+79008889900" },
            new Trainer { FullName = "Лебедев Павел", Specialization = "Кроссфит, Гимнастика", Phone = "+79009990011" },
            new Trainer { FullName = "Власова Наталья", Specialization = "Йога, Медитация", Phone = "+79010001122" },
            new Trainer { FullName = "Кузнецов Виктор", Specialization = "TRX, Круговая тренировка", Phone = "+79011112233" },
            new Trainer { FullName = "Павлова Юлия", Specialization = "Стретчинг, Пилатес", Phone = "+79012223344" },
            new Trainer { FullName = "Соколов Роман", Specialization = "Силовая, Атлетическая гимнастика", Phone = "+79013334455" },
            new Trainer { FullName = "Дьячкова Ксения", Specialization = "Zumba, Step-аэробика", Phone = "+79014445566" },
            new Trainer { FullName = "Медведев Андрей", Specialization = "Бокс, функциональный бой", Phone = "+79015556677" },
            new Trainer { FullName = "Зайцева Татьяна", Specialization = "Body Sculpt, Core", Phone = "+79016667788" },
            new Trainer { FullName = "Осипов Глеб", Specialization = "TRX, Кроссфит", Phone = "+79017778899" },
            new Trainer { FullName = "Фролова Ольга", Specialization = "Dance Fitness", Phone = "+79018889900" },
            new Trainer { FullName = "Никитин Максим", Specialization = "HIIT, Интервальная тренировка", Phone = "+79019990011" },
            new Trainer { FullName = "Щербакова Елена", Specialization = "Йога-нидра, Релакс", Phone = "+79020001122" }
        };
        db.Trainers.AddRange(trainers);
        await db.SaveChangesAsync();
        Console.WriteLine($"Добавлено {trainers.Count} тренеров.");

        // 2. Добавляем клиентов
        var members = new List<Member>
        {
            new Member { FullName = "Иванова Анна Петровна", Phone = "+7 916 123 45 67", Email = "anna.ivanova@mail.ru", Status = "Активный" },
            new Member { FullName = "Петров Сергей Алексеевич", Phone = "+7 903 987 65 43", Email = "s.petrov@example.com", Status = "Активный" },
            new Member { FullName = "Смирнова Елена Владимировна", Phone = "+7 910 456 78 90", Email = "lena.s@yandex.ru", Status = "Активный" },
            new Member { FullName = "Козлов Дмитрий Игоревич", Phone = "+7 925 234 56 78", Email = "dkozlov@mail.com", Status = "Активный" },
            new Member { FullName = "Морозова Ольга Сергеевна", Phone = "+7 909 876 54 32", Email = "morozova.o@example.ru", Status = "Новый" },
            new Member { FullName = "Новиков Александр Павлович", Phone = "+7 926 345 67 89", Email = "a.novikov@bk.ru", Status = "Активный" },
            new Member { FullName = "Васильева Мария Андреевна", Phone = "+7 912 654 32 10", Email = "vasilieva.m@inbox.ru", Status = "Активный" },
            new Member { FullName = "Фёдоров Иван Сергеевич", Phone = "+7 921 111 22 33", Email = "fedorov.i@example.com", Status = "Заморожен" },
            new Member { FullName = "Егорова Наталья Юрьевна", Phone = "+7 905 444 55 66", Email = "egorova_n@mail.ru", Status = "Активный" },
            new Member { FullName = "Волков Роман Викторович", Phone = "+7 915 777 88 99", Email = "volkov.r@yandex.ru", Status = "Активный" },
            new Member { FullName = "Зайцева Татьяна Дмитриевна", Phone = "+7 904 333 22 11", Email = "zaytseva@bk.ru", Status = "Активный" },
            new Member { FullName = "Соколов Павел Андреевич", Phone = "+7 917 555 66 77", Email = "p.sokolov@example.com", Status = "Активный" },
            new Member { FullName = "Лебедева Юлия Алексеевна", Phone = "+7 911 888 99 00", Email = "lebedevaj@mail.ru", Status = "Новый" },
            new Member { FullName = "Кузнецов Андрей Викторович", Phone = "+7 922 444 55 66", Email = "akuznetsov@example.ru", Status = "Активный" },
            new Member { FullName = "Павлова Екатерина Сергеевна", Phone = "+7 919 222 33 44", Email = "pavlova.k@yandex.ru", Status = "Активный" },
            new Member { FullName = "Гришин Максим Олегович", Phone = "+7 914 666 77 88", Email = "grishin_max@mail.ru", Status = "Заморожен" },
            new Member { FullName = "Соболева Анастасия Романовна", Phone = "+7 908 999 00 11", Email = "soboleva.n@example.com", Status = "Активный" },
            new Member { FullName = "Тихонова Ирина Витальевна", Phone = "+7 913 111 22 33", Email = "irina.t@yandex.ru", Status = "Активный" },
            new Member { FullName = "Белов Алексей Николаевич", Phone = "+7 920 555 44 33", Email = "belov.a@mail.ru", Status = "Активный" },
            new Member { FullName = "Власова Оксана Петровна", Phone = "+7 918 777 66 55", Email = "vlasova@bk.ru", Status = "Активный" },
            new Member { FullName = "Королёв Денис Евгеньевич", Phone = "+7 909 333 44 55", Email = "korolev.den@example.com", Status = "Активный" },
            new Member { FullName = "Медведева Анна Игоревна", Phone = "+7 924 222 11 00", Email = "medvedeva.a@mail.ru", Status = "Новый" },
            new Member { FullName = "Осипов Юрий Владимирович", Phone = "+7 901 444 55 66", Email = "osipov.u@yandex.ru", Status = "Активный" },
            new Member { FullName = "Никитина Елена Сергеевна", Phone = "+7 923 666 77 88", Email = "nikitina@example.ru", Status = "Активный" },
            new Member { FullName = "Щербакова Мария Дмитриевна", Phone = "+7 905 888 99 00", Email = "scherbakova@mail.ru", Status = "Активный" },
            new Member { FullName = "Кузнецова Ольга Андреевна", Phone = "+7 916 333 22 11", Email = "kuznetsova.olga@yandex.ru", Status = "Активный" },
            new Member { FullName = "Громов Сергей Павлович", Phone = "+7 910 777 88 99", Email = "gromov.s@bk.ru", Status = "Активный" },
            new Member { FullName = "Фролова Дарья Ильинична", Phone = "+7 912 555 44 33", Email = "frolova.d@example.com", Status = "Новый" },
            new Member { FullName = "Морозов Артём Алексеевич", Phone = "+7 917 444 55 66", Email = "morozov@mail.ru", Status = "Активный" },
            new Member { FullName = "Коваленко Наталья Сергеевна", Phone = "+7 915 222 33 44", Email = "kovalenko@yandex.ru", Status = "Активный" },
            new Member { FullName = "Лебедев Илья Викторович", Phone = "+7 919 111 22 33", Email = "ilya.leb@example.ru", Status = "Заморожен" },
            new Member { FullName = "Новикова Екатерина Дмитриевна", Phone = "+7 921 444 55 66", Email = "novikova@mail.ru", Status = "Активный" },
            new Member { FullName = "Смирнов Андрей Николаевич", Phone = "+7 904 777 66 55", Email = "smirnov.and@yandex.ru", Status = "Активный" },
            new Member { FullName = "Павлов Дмитрий Сергеевич", Phone = "+7 911 888 77 66", Email = "pavlov.d@bk.ru", Status = "Активный" },
            new Member { FullName = "Егорова Анна Владимировна", Phone = "+7 925 333 22 11", Email = "egorova.anna@example.com", Status = "Активный" },
            new Member { FullName = "Васильев Роман Игоревич", Phone = "+7 909 666 55 44", Email = "vasiliev.roman@mail.ru", Status = "Активный" },
            new Member { FullName = "Зайцев Максим Юрьевич", Phone = "+7 918 222 11 00", Email = "zaycev.m@yandex.ru", Status = "Новый" },
            new Member { FullName = "Соколова Ирина Алексеевна", Phone = "+7 914 555 44 33", Email = "sokoli@example.ru", Status = "Активный" },
            new Member { FullName = "Михайлова Татьяна Олеговна", Phone = "+7 923 777 88 99", Email = "mikhailova@mail.ru", Status = "Активный" },
            new Member { FullName = "Алексеев Константин Павлович", Phone = "+7 916 888 99 00", Email = "alexeev.k@bk.ru", Status = "Активный" },
            new Member { FullName = "Романова Елена Сергеевна", Phone = "+7 920 111 22 33", Email = "romanova.l@yandex.ru", Status = "Активный" },
            new Member { FullName = "Орлов Николай Андреевич", Phone = "+7 902 333 44 55", Email = "orlov.n@example.com", Status = "Активный" },
            new Member { FullName = "Макарова Юлия Викторовна", Phone = "+7 913 444 55 66", Email = "makarova@mail.ru", Status = "Активный" },
            new Member { FullName = "Никитин Сергей Дмитриевич", Phone = "+7 905 222 33 44", Email = "nikitin.s@yandex.ru", Status = "Заморожен" },
            new Member { FullName = "Фёдорова Оксана Андреевна", Phone = "+7 919 555 66 77", Email = "fedorova@example.ru", Status = "Активный" },
            new Member { FullName = "Борисов Алексей Викторович", Phone = "+7 921 666 77 88", Email = "borisov.a@mail.ru", Status = "Активный" },
            new Member { FullName = "Григорьева Надежда Петровна", Phone = "+7 915 777 88 99", Email = "grigor@yandex.ru", Status = "Активный" },
            new Member { FullName = "Емельянов Денис Романович", Phone = "+7 917 888 99 00", Email = "emelyanov@bk.ru", Status = "Активный" },
            new Member { FullName = "Кудрявцева Мария Игоревна", Phone = "+7 910 222 33 44", Email = "kudr@example.com", Status = "Новый" },
            new Member { FullName = "Гусев Андрей Сергеевич", Phone = "+7 925 444 55 66", Email = "gusev.andrey@mail.ru", Status = "Активный" },
            new Member { FullName = "Чернова Екатерина Алексеевна", Phone = "+7 904 555 66 77", Email = "chernova@yandex.ru", Status = "Активный" },
            new Member { FullName = "Степанов Илья Владимирович", Phone = "+7 911 666 77 88", Email = "stepanov.i@bk.ru", Status = "Заморожен" },
            new Member { FullName = "Николаева Анна Дмитриевна", Phone = "+7 923 888 99 00", Email = "nikolaeva@example.ru", Status = "Активный" },
            new Member { FullName = "Захаров Максим Олегович", Phone = "+7 909 111 22 33", Email = "zakharov@mail.ru", Status = "Активный" },
            new Member { FullName = "Соловьёва Ольга Викторовна", Phone = "+7 918 333 44 55", Email = "solovyeva@yandex.ru", Status = "Активный" },
            new Member { FullName = "Беляев Павел Андреевич", Phone = "+7 914 555 66 77", Email = "belyaev@bk.ru", Status = "Активный" },
            new Member { FullName = "Тарасова Ирина Евгеньевна", Phone = "+7 916 666 77 88", Email = "tarasova@example.com", Status = "Активный" },
            new Member { FullName = "Денисов Артём Сергеевич", Phone = "+7 920 777 88 99", Email = "denisov@mail.ru", Status = "Активный" },
            new Member { FullName = "Крылова Наталья Юрьевна", Phone = "+7 902 444 55 66", Email = "krylov@yandex.ru", Status = "Новый" },
            new Member { FullName = "Ильин Роман Дмитриевич", Phone = "+7 913 555 66 77", Email = "ilin.r@bk.ru", Status = "Активный" },
            new Member { FullName = "Тихомирова Елена Андреевна", Phone = "+7 905 777 88 99", Email = "tikhomirova@example.com", Status = "Активный" },
            new Member { FullName = "Комаров Денис Павлович", Phone = "+7 919 888 99 00", Email = "komarov@mail.ru", Status = "Активный" },
            new Member { FullName = "Савельева Анна Игоревна", Phone = "+7 921 111 22 33", Email = "savelyeva@yandex.ru", Status = "Активный" },
            new Member { FullName = "Назаров Сергей Викторович", Phone = "+7 915 222 33 44", Email = "nazarov@bk.ru", Status = "Заморожен" },
            new Member { FullName = "Полякова Мария Олеговна", Phone = "+7 925 333 44 55", Email = "polyakova@example.ru", Status = "Активный" },
            new Member { FullName = "Жуков Алексей Николаевич", Phone = "+7 910 444 55 66", Email = "zhukov@mail.ru", Status = "Активный" },
            new Member { FullName = "Сидорова Екатерина Дмитриевна", Phone = "+7 904 555 66 77", Email = "sidorova@yandex.ru", Status = "Активный" },
            new Member { FullName = "Сергеев Иван Алексеевич", Phone = "+7 911 666 77 88", Email = "sergeev@bk.ru", Status = "Активный" },
            new Member { FullName = "Рожкова Ольга Сергеевна", Phone = "+7 923 777 88 99", Email = "rozhkova@example.com", Status = "Новый" },
            new Member { FullName = "Лавров Андрей Юрьевич", Phone = "+7 909 888 99 00", Email = "lavrov@mail.ru", Status = "Активный" },
            new Member { FullName = "Афанасьева Татьяна Викторовна", Phone = "+7 918 111 22 33", Email = "afanasyeva@yandex.ru", Status = "Активный" },
            new Member { FullName = "Ермаков Дмитрий Сергеевич", Phone = "+7 914 222 33 44", Email = "ermakov@bk.ru", Status = "Активный" },
            new Member { FullName = "Коршунова Анастасия Павловна", Phone = "+7 916 333 44 55", Email = "korshunova@example.ru", Status = "Активный" },
            new Member { FullName = "Фомин Роман Игоревич", Phone = "+7 920 444 55 66", Email = "fomin@mail.ru", Status = "Заморожен" },
            new Member { FullName = "Веселова Елена Владимировна", Phone = "+7 902 555 66 77", Email = "veselova@yandex.ru", Status = "Активный" },
            new Member { FullName = "Гордеев Максим Андреевич", Phone = "+7 913 666 77 88", Email = "gordeev@bk.ru", Status = "Активный" },
            new Member { FullName = "Суворова Анна Дмитриевна", Phone = "+7 905 777 88 99", Email = "suvorova@example.com", Status = "Активный" },
            new Member { FullName = "Богданов Артём Сергеевич", Phone = "+7 919 888 99 00", Email = "bogdanov@mail.ru", Status = "Активный" },
            new Member { FullName = "Овчинникова Ирина Викторовна", Phone = "+7 921 111 22 33", Email = "ovchinnikova@yandex.ru", Status = "Новый" },
            new Member { FullName = "Силин Павел Олегович", Phone = "+7 915 222 33 44", Email = "silin@bk.ru", Status = "Активный" },
            new Member { FullName = "Дорофеева Наталья Андреевна", Phone = "+7 925 333 44 55", Email = "dorofeeva@example.ru", Status = "Активный" },
            new Member { FullName = "Константинов Егор Сергеевич", Phone = "+7 910 444 55 66", Email = "konstantinov@mail.ru", Status = "Активный" },
            new Member { FullName = "Ткачёва Ольга Дмитриевна", Phone = "+7 904 555 66 77", Email = "tkacheva@yandex.ru", Status = "Активный" },
            new Member { FullName = "Малышев Иван Павлович", Phone = "+7 911 666 77 88", Email = "malyshev@bk.ru", Status = "Активный" },
            new Member { FullName = "Боброва Анна Сергеевна", Phone = "+7 923 777 88 99", Email = "bobrova@example.com", Status = "Новый" },
            new Member { FullName = "Зуев Денис Алексеевич", Phone = "+7 909 888 99 00", Email = "zuev@mail.ru", Status = "Активный" },
            new Member { FullName = "Виноградова Екатерина Юрьевна", Phone = "+7 918 111 22 33", Email = "vinogradova@yandex.ru", Status = "Активный" },
            new Member { FullName = "Колесников Роман Викторович", Phone = "+7 914 222 33 44", Email = "kolesnikov@bk.ru", Status = "Активный" },
            new Member { FullName = "Серова Мария Игоревна", Phone = "+7 916 333 44 55", Email = "serova@example.ru", Status = "Активный" },
            new Member { FullName = "Трофимов Андрей Дмитриевич", Phone = "+7 920 444 55 66", Email = "trofimov@mail.ru", Status = "Активный" },
            new Member { FullName = "Фадеева Ольга Сергеевна", Phone = "+7 902 555 66 77", Email = "fadeeva@yandex.ru", Status = "Активный" },
            new Member { FullName = "Лапин Максим Андреевич", Phone = "+7 913 666 77 88", Email = "lapin@bk.ru", Status = "Активный" },
            new Member { FullName = "Панов Дмитрий Олегович", Phone = "+7 905 777 88 99", Email = "panov@example.com", Status = "Заморожен" },
            new Member { FullName = "Лыткина Анна Владимировна", Phone = "+7 919 888 99 00", Email = "lytkina@mail.ru", Status = "Активный" },
            new Member { FullName = "Федосеев Сергей Игоревич", Phone = "+7 921 111 22 33", Email = "fedoseev@yandex.ru", Status = "Активный" },
            new Member { FullName = "Крюкова Екатерина Павловна", Phone = "+7 915 222 33 44", Email = "kryukova@bk.ru", Status = "Активный" },
            new Member { FullName = "Субботин Алексей Викторович", Phone = "+7 925 333 44 55", Email = "subbotin@example.ru", Status = "Новый" },
            new Member { FullName = "Цветкова Мария Дмитриевна", Phone = "+7 910 444 55 66", Email = "tsvetkova@mail.ru", Status = "Активный" },
            new Member { FullName = "Чистяков Роман Андреевич", Phone = "+7 904 555 66 77", Email = "chistyakov@yandex.ru", Status = "Активный" }
        };
        db.Members.AddRange(members);
        await db.SaveChangesAsync();
        Console.WriteLine($"Добавлено {members.Count} клиентов.");

        // 3. Добавляем занятий 
        var startDate = new DateTime(2026, 5, 1); 
        var endDate = new DateTime(2026, 6, 28);  

        int startDayOfWeek = (int)startDate.DayOfWeek;

        var classes = new List<GroupClass>();

        var weeklySchedule = new Dictionary<int, List<(string Name, int StartHour, int EndHour, string Room, int TrainerId)>>
    {
        // Понедельник 
        { 1, new List<(string, int, int, string, int)> {
            ("Йога", 9, 10, "Зал 1", 1),
            ("Силовая", 11, 12, "Тренажерный зал", 3),
            ("Zumba", 13, 14, "Зал 2", 6),
            ("CrossFit", 17, 18, "Кроссфит зал", 5),
           ("Body Pump", 18, 19, "Зал 1", 8),
            ("Пилатес", 20, 21, "Зал 3", 2)
        }},
        // Вторник 
        { 2, new List<(string, int, int, string, int)> {
            ("Функциональный тренинг", 8, 9, "Зал 2", 4),
            ("TRX", 10, 11, "Зал 1", 11),
            ("HIIT", 12, 13, "Кроссфит зал", 19),
            ("Бокс", 16, 17, "Боксерский ринг", 7),
            ("Йога-нидра", 18, 19, "Зал 3", 20),
            ("Zumba", 19, 20, "Зал 2", 14)
        }},
        // Среда 
        { 3, new List<(string, int, int, string, int)> {
            ("Стретчинг", 9, 10, "Зал 3", 12),
            ("Круговая тренировка", 12, 13, "Тренажерный зал", 11),
            ("Body Sculpt", 15, 16, "Зал 1", 16),
            ("Кикбоксинг", 17, 18, "Боксерский ринг", 15),
            ("Пилатес", 18, 19, "Зал 3", 2),
            ("CrossFit", 20, 21, "Кроссфит зал", 9)
        }},
        // Четверг
        { 4, new List<(string, int, int, string, int)> {
            ("Йога", 8, 9, "Зал 1", 10),
            ("HIIT", 10, 11, "Кроссфит зал", 19),
            ("Dance Fitness", 13, 14, "Зал 2", 18),
            ("Силовая", 17, 18, "Тренажерный зал", 13),
           ("TRX", 19, 20, "Зал 1", 17)
        }},
        // Пятница 
        { 5, new List<(string, int, int, string, int)> {
            ("Body Pump", 9, 10, "Зал 1", 8),
            ("Функциональный тренинг", 11, 12, "Зал 2", 4),
            ("Степ-аэробика", 16, 17, "Зал 2", 14),
            ("Бокс", 18, 19, "Боксерский ринг", 7),
            ("Йога + Медитация", 19, 20, "Зал 3", 1)
        }},
        // Суббота 
        { 6, new List<(string, int, int, string, int)> {
            ("CrossFit", 10, 11, "Кроссфит зал", 5),
            ("Zumba", 12, 13, "Зал 2", 6),
            ("Core", 14, 15, "Зал 1", 16)
        }},
        // Воскресенье 
        { 0, new List<(string, int, int, string, int)> {
            ("Body Sculpt", 10, 11, "Зал 1", 16),
            ("Пилатес", 11, 12, "Зал 3", 2),
            ("Relax-йога", 13, 14, "Зал 3", 20)
        }}
    };

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            int dayOfWeek = (int)date.DayOfWeek;
            if (weeklySchedule.ContainsKey(dayOfWeek))
            {
                foreach (var slot in weeklySchedule[dayOfWeek])
                {
                    classes.Add(new GroupClass
                    {
                        ClassName = slot.Name,
                        StartDateTime = date.Date.AddHours(slot.StartHour),
                        EndDateTime = date.Date.AddHours(slot.EndHour),
                        Room = slot.Room,
                        TrainerId = slot.TrainerId,
                        MaxCapacity = 15 
                    });
                }
            }
        }

        db.GroupClasses.AddRange(classes);
        await db.SaveChangesAsync();
        Console.WriteLine($"Добавлено {classes.Count} занятий на неделю.");

        // 4. Запись клиентов на занятия (по интересам)
        var enrollments = new List<Enrollment>();
        var random = new Random();

        foreach (var member in members)
        {
            int classesToEnroll = random.Next(1, 4);

            var availableClasses = classes.OrderBy(x => random.Next()).Take(classesToEnroll).ToList();

            foreach (var cls in availableClasses)
            {
                if (!enrollments.Any(e => e.MemberId == member.Id && e.ClassId == cls.Id))
                {
                    enrollments.Add(new Enrollment
                    {
                        MemberId = member.Id,
                        ClassId = cls.Id,
                        Status = "Записан",
                        Attended = null
                    });
                }
            }
        }

        db.Enrollments.AddRange(enrollments);
        await db.SaveChangesAsync();
        Console.WriteLine($"Добавлено {enrollments.Count} записей на занятия (автоматически).");

        // 5. Добавляем платежи 
        var payments = new List<Payment>();
        var activeMembers = members.Where(m => m.Status == "Активный").ToList();

        foreach (var member in activeMembers)
        {
            payments.Add(new Payment
            {
                MemberId = member.Id,
                Amount = random.Next(1500, 5001), 
                PaymentDate = DateTime.Today.AddDays(-random.Next(1, 30)), 
                Type = random.Next(1, 3) == 1 ? "Разовое занятие" : "Абонемент"
            });
        }

        db.Payments.AddRange(payments);
        await db.SaveChangesAsync();
        Console.WriteLine($"Добавлено {payments.Count} платежей (по одному для каждого активного клиента).");

        // 6. Добавляем задачи
        var tasks = new List<TaskItem>
        {
            new TaskItem
            {
                Title = "Закупить новый инвентарь",
                Description = "Купить коврики для йоги и гантели",
                DueDate = DateTime.Today.AddDays(3),
                Priority = "Высокий",
                Status = "В работе"
            },
            new TaskItem
            {
                Title = "Обновить расписание",
                Description = "Добавить занятия на следующую неделю",
                DueDate = DateTime.Today.AddDays(7),
                Priority = "Средний",
                Status = "В работе"
            },
            new TaskItem
            {
                Title = "Провести инструктаж",
                Description = "Инструктаж по технике безопасности для новых клиентов",
                DueDate = DateTime.Today.AddDays(2),
                Priority = "Высокий",
                Status = "Запланировано"
            }
        };
        db.Tasks.AddRange(tasks);
        await db.SaveChangesAsync();
        Console.WriteLine($"Добавлено {tasks.Count} задач.");

        Console.WriteLine("--- ИНИЦИАЛИЗАЦИЯ ЗАВЕРШЕНА ---");
    }
    else
    {
        Console.WriteLine("База данных уже содержит данные. Инициализация пропущена.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

Console.WriteLine("Приложение запущено. Нажмите Ctrl+C для остановки.");
app.Run();