namespace adv01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 01
            //generics is  feature in C# that allows you to create classes, methods that can work with any data type and  It provides type safety 
            //we us generics to create reusable code that can work with different data types has  type safety and performance
            #endregion
            #region question 02
            //    public class Container<T>
            //{
            //    private T _item;
            //    public void Add(T item) => _item = item;
            //    public T Get() => _item;
            //}
            #endregion
            #region question 03
            //    public class Pair<TKey, TValue>
            //{
            //    public TKey Key { get; set; }
            //    public TValue Value { get; set; }
            //}
            #endregion
            #region question 04
            //    public void Swap<T>(ref T a, ref T b)
            //{
            //    T temp = a;
            //    a = b;
            //    b = temp;
            //}
            #endregion
            #region question 05
            //    public T FindMax<T>(T a, T b) where T : IComparable<T>
            //{
            //    return a.CompareTo(b) > 0 ? a : b;
            //}
            #endregion
            #region question 06
            //    public interface IRepository<T>
            //{
            //    void Add(T entity);
            //    T GetById(int id);
            //}
            #endregion
            #region question 07
            // Type must be a value type.

            #endregion
            #region question 08
            //Type must be a reference type.
            //class Repo<T> where T : class
            #endregion
            #region question 09
            // Type must have a public parameterless constructor.
            // T Create<T>() where T : new() => new T();
            #endregion
            #region question10
            //Type must implement a specific interface.
            // where T : IDisposable
            #endregion
            #region question 11
            //  Type must be or derive from a specific class.
            // where T : Employee
            #endregion
            #region question 12
            //  public class Manager<T> where T : class, IComparable<T>, 
            #endregion
            #region question 13
            //The default keyword returns the default value for a type
            #endregion
            #region question 14

            #endregion
            #region question 15
            //Covariance(out): Allows using a more derived type and Valid for return types.
            #endregion
            #region question16
            //Contravariance(in): Allows using a more generic type  and Valid for input parameters.
            #endregion
            #region question 17
            //Covariance: Reverses assignment compatibility(Moving "Down" the hierarchy to "Up")
            //Contravariance: Reverses assignment compatibility(Moving "Up" the hierarchy to "Down")
            #endregion
            #region question 18
            //Static members are not shared across different closed types.
            #endregion
            #region question 19
            // class MyList<T> : BaseList<T>(Open)
            #endregion
            #region question 20
        //    public class Cache<TKey, TValue>
        //{
        //    private readonly Dictionary<TKey, (TValue Value, DateTime Expiry)> _store = new();

        //    public void Add(TKey key, TValue value, TimeSpan lifespan)
        //        => _store[key] = (value, DateTime.Now.Add(lifespan));

        //    public bool Contains(TKey key)
        //        => _store.ContainsKey(key) && _store[key].Expiry > DateTime.Now;

        //    public TValue Get(TKey key)
        //        => Contains(key) ? _store[key].Value : default;

        //    public void Remove(TKey key) => _store.Remove(key);
        //}
        #endregion

    }
    }
}
