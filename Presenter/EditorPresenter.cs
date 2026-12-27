using BusinessLogic;
using Shared;

namespace Presenter;

public class EditorPresenter
{
    private readonly IEditorView view;
    private readonly IOrderWriter writer;

    /// <summary>Подписывается на сохранение карточки заказа</summary>
    /// <param name="view">Редактор заказа</param>
    /// <param name="writer">Операции записи фасада</param>
    public EditorPresenter(IEditorView view, IOrderWriter writer)
    {
        this.view = view;
        this.writer = writer;
        view.SaveRequested += Save;
    }

    /// <summary>Передаёт заказ фасаду и закрывает окно только при успехе</summary>
    /// <param name="draft">Введённые данные</param>
    private void Save(OrderDto draft)
    {
        var order = OrderMapper.ToOrder(draft);
        if (order.ID == 0) writer.Add(order);
        else writer.Update(order);
        view.Accept();
    }
}
