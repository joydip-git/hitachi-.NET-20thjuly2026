namespace TestClient
{
    public class PersonManager
    {
        public Person? Get(int id)
        {
            PersonRepository repo = new();
            Person? found = null;
            foreach (var item in repo.People)
            {
                if(item.Id == id)
                {
                    found = item;
                    break;
                }
            }
            return found;
        }
    }
}
