namespace PmsApp.CoreInfastructure.Abstractions
{
    public interface IDataAccessManager<T,TPkey>
    {
        T Add(T data);
        T Update(TPkey id, T data);
        T Delete(TPkey id);
        IReadOnlyCollection<T> GetAll();
        T? Get(TPkey id);
    }
}
