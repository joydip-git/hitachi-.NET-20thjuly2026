// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//ServiceCollection
ContainerBuilder builder = new();
builder.Add<IProvider, Provider>();
builder.Services.ToList().ForEach(s => Console.WriteLine(s.Name));
//ServiceProvider
Container container = builder.BuildContainer();
var p = container.GetServiceInstance<Provider>();
Console.WriteLine(p.GetData());


interface IProvider
{
    string GetData();
}
class Provider : IProvider
{
    public string GetData() => "data";
}
public class Container
{
    private ICollection<Type> registeredServices;
    public Container(ICollection<Type>? services)
    {
        this.registeredServices = services;
    }

    public ICollection<Type> RegisteredServices { get => registeredServices; set => registeredServices = value; }

    public T GetServiceInstance<T>()
    {
        if (RegisteredServices.ToList().Any(t => t == typeof(T)))
        {
            return (T)Activator.CreateInstance(typeof(T));
        }
        else
            throw new Exception("service not registered");
    }
}
class ContainerBuilder
{
    private Container container = new(null);
    public ICollection<Type> Services { get; set; } = [];
    public ContainerBuilder Add<TInterface, TClass>()
    {
        //typeof(TClass).GetInterfaces().ToList().Any(t => typeof(TInterface) == t);
        Services.Add(typeof(TClass));
        return this;
    }
    public Container BuildContainer()
    {
        container.RegisteredServices = Services;
        return container;
    }
}

