namespace YoungGeneral.Anylizers
{
    public class AnylisisInfo
    {
        public List<AnylisisError> AnylisisErrors = new(1);

        public List<CodeUnit> CodeUnits = new(1);

        public TimeSpan AnylisisTime;
    }
}