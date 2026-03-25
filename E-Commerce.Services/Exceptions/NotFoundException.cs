namespace E_Commerce.Services.Exceptions;

public abstract class  NotFoundException(string message) : Exception(message)
{

}

public sealed class ProductNotFoundException(int id): NotFoundException($"Product {id} Not Found");
public sealed class BasketNotFoundException(string id) : NotFoundException($"Basket {id} Not Found");