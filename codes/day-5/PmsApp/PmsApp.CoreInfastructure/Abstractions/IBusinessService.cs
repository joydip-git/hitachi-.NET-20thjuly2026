using PmsApp.DTOs;

namespace PmsApp.CoreInfastructure.Abstractions
{
    public interface IBusinessService<T, TPkey, TChoice> where TChoice : struct
    {
        T InsertProduct(T data);
        T EditProduct(TPkey id, T data);
        T RemoveProduct(TPkey id);
        IReadOnlyCollection<T>? FetchProducts(TChoice? choice = null);
        T? FetchProduct(TPkey id);
    }
}
