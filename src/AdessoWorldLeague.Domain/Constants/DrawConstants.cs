namespace AdessoWorldLeague.Domain.Constants;

public static class DrawConstants
{
    public static readonly string[] GroupNames = { "A", "B", "C", "D", "E", "F", "G", "H" };
    

    public static class CacheKeys
    {
        public const string Teams = "Teams_All";
        public const string Countries = "Countries_All";
    }
    

    public static class CacheDurations
    {
        public const int Teams = 60; 
        public const int Countries = 60; 
    }
}

