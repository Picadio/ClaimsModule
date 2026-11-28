namespace ClaimsModule.Application.Reserves.Ports;

public interface IReservePostingQueue
{
    string Enqueue(ReservePostingTarget target);
}
