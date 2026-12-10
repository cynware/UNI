namespace Proiect1
{
    public sealed class ModerationLogRepository
    {
        private readonly static Lazy<ModerationLogRepository> instance = new Lazy<ModerationLogRepository>(() => new ModerationLogRepository());

        private ModerationLogRepository()
        {
            
        }

        public static ModerationLogRepository Instance = instance.Value;
    }
}