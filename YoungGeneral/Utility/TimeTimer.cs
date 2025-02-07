namespace YoungGeneral.Utility
{
    public class TimeTimer
    {
        private DateTime _startTime;

        public static TimeTimer StartTimer()
        {
            return new TimeTimer();
        }

        private TimeTimer()
        {
            Start();
        }

        public void Start()
        {
            _startTime = DateTime.UtcNow;
        }

        public TimeSpan GetTimeFromStart()
        {
            return DateTime.UtcNow - _startTime;
        }
    }
}
