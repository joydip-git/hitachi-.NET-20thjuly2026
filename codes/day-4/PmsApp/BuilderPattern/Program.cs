HouseBuilder builder = new();
House house = builder.Build();

house = builder
    .AddGarden()
    .Build();

house = builder
    .AddPool()
    .Build();

class Pool { }
class Garden { }
class House
{
    public Pool? Pool { get; set; }
    public Garden? Garden { get; set; }
}

class HouseBuilder
{
    private House house = new();

    public HouseBuilder AddPool()
    {
        house.Pool = new Pool();
        return this;
    }
    public HouseBuilder AddGarden()
    {
        house.Garden = new();
        return this;
    }

    public House Build() => house;
}