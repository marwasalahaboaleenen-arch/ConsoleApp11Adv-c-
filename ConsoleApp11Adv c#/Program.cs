namespace ConsoleApp11Adv_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Generics - Theoretical Questions
            #region Q1
            // Q1: What is a generic class? Why use generics?

            //A generic class is a class that works with any data type using a type parameter.

            //Why use Generics?
            //1) Type Safety → prevents runtime casting errors
            //2) Code Reusability → one class works with many types
            //3) Performance → avoids boxing/unboxing with value types

            #endregion

            #region Q2
            // Q2: Write a generic class Container<T> with Add and Get methods.

            //class Container<T>
            //{
            //    private T item;

            //    public void Add(T value)
            //    {
            //        item = value;
            //    }

            //    public T Get()
            //    {
            //        return item;
            //    }
            //}

            #endregion

            #region Q3
            // Q3: What are multiple type parameters? Write Pair<TKey, TValue>.

            //Multiple type parameters allow a class to work with more than one type.

            //class Pair<TKey, TValue>
            //{
            //    public TKey Key { get; set; }
            //    public TValue Value { get; set; }

            //    public Pair(TKey key, TValue value)
            //    {
            //        Key = key;
            //        Value = value;
            //    }
            //}
            #endregion

            #region Q4
            // Q4: What is a generic method? Write Swap<T>.

            //A generic method works with any type.

            //static void Swap<T>(ref T a, ref T b)
            //{
            //    T temp = a;
            //    a = b;
            //    b = temp;
            //}

            #endregion

            #region Q5
            // Q5: Write FindMax<T>.

            //static T FindMax<T>(T a, T b) where T : IComparable<T>
            //{
            //    return a.CompareTo(b) > 0 ? a : b;
            

            #endregion

            #region Q6
            // Q6: What is a generic interface? Write IRepository<T>.

            //A generic interface defines a contract for any type.

            //interface IRepository<T>
            //{
            //    void Add(T item);
            //    T GetById(int id);
            //    List<T> GetAll();
            //    void Remove(int id);
            //}

            #endregion

            #region Q7
            // Q7: What is the 'struct' constraint?

            //Ensures T is a value type.

            //class ValueContainer<T> where T : struct
            //{
            //    public T Value { get; set; }
            //}

            #endregion

            #region Q8
            // Q8: What is the 'class' constraint?

            //Ensures T is a reference type.

            //class ReferenceContainer<T> where T : class
            //{
            //    public T Value { get; set; }
            //}

            #endregion

            #region Q9
            // Q9: What is the 'new()' constraint?

            //Requires a parameterless constructor.

            //class Creator<T> where T : new()
            //{
            //    public T Create() => new T();
            //}

            #endregion

            #region Q10
            // Q10: Interface constraint example.

            //class Printer<T> where T : IPrintable
            //{
            //    public void PrintItem(T item)
            //    {
            //        item.Print();
            //    }
            //}

            #endregion

            #region 11
            // Q11: Base class constraint example.

            //class TicketProcessor<T> where T : Ticket
            //{
            //    public void PrintTicket(T ticket)
            //    {
            //        ticket.Print();
            //    }
            //}

            #endregion

            #region 12
            // Q12: Multiple constraints example.

            //class Manager<T> where T : class, IPrintable, new()
            //{
            //    public T CreateAndPrint()
            //    {
            //        T obj = new T();
            //        obj.Print();
            //        return obj;
            //    }
            //}

            #endregion

            #region Q13
            // Q13: What does default keyword do in generics?

            //default(T) returns the default value of type T.

            //Examples:
            //int -> 0
            //bool -> false
            //string -> null
            #endregion

            #region Q14
            // Q14: SafeList<T>

            //class SafeList<T>
            //{
            //    private List<T> list = new List<T>();

            //    public void Add(T item) => list.Add(item);

            //    public T Get(int index)
            //    {
            //        if (index < 0 || index >= list.Count)
            //            return default(T);

            //        return list[index];
            //    }
            //}
            #endregion

            #region Q15
            // Q15: What is covariance? (out)

            //Covariance allows using a more derived type.

            //interface IReadOnlyBox<out T>
            //{
            //    T Get();
            //}
            #endregion

            #region Q16
            // Q16: What is contravariance? (in)

            //Contravariance allows using a more base type.

            //interface IWriter<in T>
            //{
            //    void Write(T value);
            //}
            #endregion

            #region 17
            // Q17: Difference between covariance & contravariance.

            //Covariance (out) → return types
            //Contravariance (in) → parameter types
            #endregion

            #region 18
            // Q18: Static members in generic types.

            //Each generic type has its own static members.

            //Example:
            //Counter<int> and Counter<string> have separate static fields.
            #endregion

            #region Q19
            // Q19: Inherit from generic class.

            //class IntRepository : Repository<int>
            //{
            //}
            #endregion

            #region Q20
            // Q20: Generic Cache<TKey, TValue>

            //class CacheItem<T>
            //{
            //    public T Value { get; set; }
            //    public DateTime Expiration { get; set; }
            //}

            //class Cache<TKey, TValue>
            //{
            //    private Dictionary<TKey, CacheItem<TValue>> cache = new();

            //    public void Add(TKey key, TValue value, int seconds)
            //    {
            //        cache[key] = new CacheItem<TValue>
            //        {
            //            Value = value,
            //            Expiration = DateTime.Now.AddSeconds(seconds)
            //        };
            //    }

            //    public TValue Get(TKey key)
            //    {
            //        if (!cache.ContainsKey(key))
            //            return default(TValue);

            //        var item = cache[key];
            //        if (DateTime.Now > item.Expiration)
            //        {
            //            cache.Remove(key);
            //            return default(TValue);
            //        }

            //        return item.Value;
            //    }

            //    public bool Contains(TKey key) => cache.ContainsKey(key);

            //    public void Remove(TKey key) => cache.Remove(key);
            //}


            #endregion

            #endregion



        }
    }
}
