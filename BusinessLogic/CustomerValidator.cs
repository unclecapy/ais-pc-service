using Model;

namespace BusinessLogic;

public sealed class CustomerValidator : IValidator<Customer>
{
    /// <summary>Проверяет имя и необязательный номер телефона</summary>
    /// <param name="customer">Введённые контактные данные</param>
    public void Validate(Customer customer)
    {
        customer.Name = customer.Name.Trim();
        customer.Phone = customer.Phone.Trim();
        if (customer.Name.Length == 0) throw new ArgumentException("Укажите имя клиента");
        if (customer.Phone.Length > 0 && (customer.Phone.Count(char.IsDigit) is < 7 or > 15 ||
            customer.Phone.Any(c => !char.IsDigit(c) && !"+() -".Contains(c))))
            throw new ArgumentException("Телефон должен содержать от 7 до 15 цифр");
    }
}
