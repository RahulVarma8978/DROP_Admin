using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class LookUpType : EntityBase
    {
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public bool IsActive { get; set; }



        // Navigation property
        public ICollection<LookUpCode> LookUpCodes { get; set; }
        public virtual ICollection<DataBroker> DataBrokers { get; set; } = new List<DataBroker>();
    }

    public class LookUpTypeIds
    {
        public static readonly Guid DataPreferenceCode = new Guid("B48F55DA-ED07-40BB-9B56-EC8AC1F04788");
        public static readonly Guid DatabrokerStatus = new Guid("325BFA7F-C307-4DCB-926F-000054A448DF");
        public static readonly Guid PaymentType = new Guid("69205A4F-A16A-47BA-A3D8-206A22326B0B");
        public static readonly Guid PaymentStatus = new Guid("EDA48655-B043-4AC8-9A8E-5513886F1747");
        public static readonly Guid ConsumerRecordStatus = new Guid("828EA995-78B6-4799-8349-736952A0A8D1");
        public static readonly Guid QuestionType = new Guid("3066B52B-82D7-4445-A3CF-9C3D42EF4FDE");
        public static readonly Guid Notes = new Guid("060AE4C1-43EC-4C3B-9576-A7C0E41CF20F");
        public static readonly Guid CommunicationType = new Guid("6D956979-B408-469E-B44C-D357E8324ACC");
        public static readonly Guid QuestionsAnswersStatus = new Guid("723ED385-B45E-4C49-9307-DC594485736D");
    }
}
