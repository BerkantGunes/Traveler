namespace SignalRApi.DAL
{
    public enum ECity
    {
        Canakkale = 1,
        Istanbul = 2,
        Ankara = 3,
        Bursa = 4,
        Hatay = 5
    }
    public class Visitor
    {
        public int VisitorId { get; set; }
        public ECity City { get; set; }
        public int CityVisitCount { get; set; }
        public DateTime VisitDate { get; set; }
    }
}
