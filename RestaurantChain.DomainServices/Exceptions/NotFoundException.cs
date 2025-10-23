namespace RestaurantChain.DomainServices.Exceptions
{
    public class NotFoundException : Exception
    {
        public int StatusCode { get; } = 404;

        public NotFoundException(int id) : base($"Запись не найдена по id {id}")
        {
        }
    }
}
