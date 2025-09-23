using CPPA.SharedKernel.DTOs.DataBrokers;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class CountryListDto
    {
        public int id { get; set; }
        public string name { get; set; }
        public int phonecode { get; set; }

        public string iso { get; set; }

    }
}