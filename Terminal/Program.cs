using Ninject;
using BusinessLogic;
using Model;

using var kernel = new StandardKernel(new SimpleConfigModule());
var logic = kernel.Get<ILogic>();
while (true)
{
    Console.WriteLine("1 Список   2 Создать   3 Изменить   4 Удалить   5 Найти   0 Выход");
    var choice = Console.ReadLine();
    if (choice is null or "0") break;
    try
    {
        switch (choice)
        {
            case "1":
                foreach (var item in logic.ReadAll()) Print(item);
                break;
            case "2": logic.Add(Input()); break;
            case "3": logic.Update(Input(Number("Номер"))); break;
            case "4": logic.Delete(Number("Номер")); break;
            case "5":
                var order = logic.ReadById(Number("Номер"));
                if (order == null) Console.WriteLine("Не найден");
                else Print(order);
                break;
        }
    }
    catch (Exception error) { Console.WriteLine(error.Message); }
}

void Print(Order o)
{
    string result = logic.Compatible(o) ? "совпадают" : "различаются";
    Console.WriteLine($"№{o.ID} {o.Customer} | {o.CpuSocket}/{o.BoardSocket} ({result}) | {o.PartsCost} + {o.AssemblyFee} = {logic.Total(o)} руб.");
}

Order Input(int id = 0) => new()
{
    ID = id, Customer = Ask("Заказчик"), CpuSocket = Ask("Сокет процессора"),
    BoardSocket = Ask("Сокет платы"), PartsCost = Number("Детали, руб."),
    AssemblyFee = Number("Работа, руб.")
};

string Ask(string label)
{
    Console.Write(label + ": ");
    return Console.ReadLine()?.Trim() ?? "";
}

int Number(string label) => int.TryParse(Ask(label), out int n)
    ? n : throw new ArgumentException("Введите целое число");
