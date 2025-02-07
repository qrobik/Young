namespace YoungGeneral.Interpreter
{
    public class Context
    {
        public sealed class GlobalContext : Context
        {
            internal GlobalContext() { }
        }

        public static readonly GlobalContext Global;

        public static Context Current { get; private set; }

        private Context Parent;

        private Dictionary<string, object> _variables;

        static Context()
        {
            Global = new GlobalContext();
            Current = new Context();
        }

        internal Context()
        {
            Parent = Current;
            _variables = new Dictionary<string, object>();
        }

        public static void AddVariable(string name, object value)
        {
            Current._variables.Add(name, value);
        }

        public static void SetVariable(string name, object value)
        {
            Current._variables[name] = value;
        }

        public static object GetValue(string name)
        {
            return Current._variables[name];
        }
    }
}
