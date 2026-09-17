namespace Travelling
{
    public class RouteManager<T>
    {

        private List<T> routeManager = new List<T>();

        public void AddItem(T item)
        {
            routeManager.Add(item);
        }

        public void Clear()
        {
            routeManager.Clear();
        }

        public int Count
        {
            get { return routeManager.Count; }
        }

        public override string ToString()
        {
            return string.Join(" -> ", routeManager);
        }

    }

}