namespace LafargeAfrica.Dtos
{
    public class CountryDto
    {
        public DemonymsDto Demonyms { get; set; }
    }

    public class DemonymsDto
    {
        public GenderedDemonym Eng { get; set; }
    }

    public class GenderedDemonym
    {
        public string M { get; set; }  // e.g., "Austrian"
        public string F { get; set; }
    }

}
