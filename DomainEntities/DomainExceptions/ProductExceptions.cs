

namespace forum.DomainEntities.DomainExceptions;

public class ProductExceptions : Exception //база ошибок - product
{
    protected  ProductExceptions(string message) : base(message)
    {
    }
}

public class ProductOutOfStock : ProductExceptions
{
    //id - productId👌
    public  ProductOutOfStock(Guid id, int requests, int available) : base($"{id} out of stock, ")
    {
    }
}

public class ArchivedProductCantBeUpdated : ProductExceptions
{
    public ArchivedProductCantBeUpdated(Guid id, string name, string description) : base($"{id} out of stock, ")
    {
    }
}