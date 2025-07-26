using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repository_UnitOfWork_Specification.Entities;
using Repository_UnitOfWork_Specification.Interfaces;

namespace Repository_UnitOfWork_Specification
{
    // Паттерн Репозиторий (Repository)
    // Абстракция для работы с данными.Скрывает логику доступа к данным и предоставляет интерфейс
    // для манипуляции объектами, улучшая тестируемость и отделяя бизнес-логику от работы с базой.

    // Паттерн Юнит оф Ворк(Unit of Work)
    // Координирует работу с несколькими репозиториями в одной транзакции.Отслеживает
    // изменения и сохраняет их атомарно, обеспечивая согласованность данных и
    // централизованное управление транзакциями.

    // Паттерн Спецификация (Specification)
    // Предоставляет способ описания бизнес-правил для выборки объектов.Спецификация инкапсулирует
    // критерии поиска и позволяет гибко комбинировать условия, улучшая читаемость и повторное использование кода.

    internal class Program
    {
        // TODO: Add specifications implementation (Self-implemented, Ardalis)
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            services
                .AddDbContext<MyDbContext>(options => options.UseInMemoryDatabase("TestDb"))
                .AddScoped<IUserRepository, UserRepository>()
                .AddScoped<IMyUnitOfWork, MyUnitOfWork>();

            var serviceProvider = services.BuildServiceProvider();
            var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();
            var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IMyUnitOfWork>();

            var users = new List<User>
            {
                new (1, "Dick"),
                new (2, "Prick"),
                new (3, "Freak"),
                new (4, "Brick"),
                new (5, "Sick")
            };

            // InMemory does not support tx, but here is an example

            //using (var tx = await unitOfWork.BeginTransactionAsync())
            //{
            //    try
            //    {
            //        userRepo.AddRange(users);

            //        await unitOfWork.SaveChangesAsync();
            //        await tx.CommitAsync();
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine(ex.Message);

            //        await tx.RollbackAsync();
            //        throw;
            //    }
            //}

            // Add users without tx
            userRepo.AddRange(users);
            await unitOfWork.SaveChangesAsync();

            dbContext.ChangeTracker.Clear();

            // Repo work
            var usersList = await userRepo.GetListAsync();
            Console.WriteLine(usersList.Count);

            var someId = usersList[0].Id;

            var user = await userRepo.GetByIdAsync(someId);

            Console.WriteLine($"{user!.Id} {user.UserName}");

            // Specification demonstration
        }
    }
}
