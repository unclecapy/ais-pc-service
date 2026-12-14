using BusinessLogic;
using Shared;
using Model;

namespace Presenter;

public static class OrderMapper
{
    public static OrderDto ToDto(Order o, ILogic logic) => new()
    {
        ID = o.ID, Customer = o.Customer, CpuSocket = o.CpuSocket,
        BoardSocket = o.BoardSocket, PartsCost = o.PartsCost, AssemblyFee = o.AssemblyFee,
        Total = logic.Total(o), Compatible = logic.Compatible(o)
    };

    public static Order ToOrder(OrderDto dto) => new()
    {
        ID = dto.ID, Customer = dto.Customer, CpuSocket = dto.CpuSocket,
        BoardSocket = dto.BoardSocket, PartsCost = dto.PartsCost, AssemblyFee = dto.AssemblyFee
    };
}
