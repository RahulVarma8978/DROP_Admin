using CPPA.Domain.Entities.Base;
using CPPA.Domain.Entities.CpaaAdmin;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class ConsumerDevice : EntityBase
    {
        public Guid Id { get; set; }
        public string DeviceInfo { get; set; }
        public Guid ConsumerGuid { get; set; }
        public Guid DeletionStatusId { get; set; }
        public Guid CategoryId { get; set; }
        [ForeignKey("ConsumerGuid")]
        public virtual Consumer Consumer { get; set; } = null!;
        [ForeignKey("DeletionStatusId")]
        public virtual DeletionStatus DeletionStatus { get; set; } = null!;
        [ForeignKey("CategoryId")]
        public virtual LookUpCode DeviceCategory { get; set; } = null!;
    }
    public class DeviceCategoryIds
    {
        public static readonly Guid MAID = new Guid("1C1BD32C-C6E6-47B2-9E45-5554A83121CC");
        public static readonly Guid TVID = new Guid("9DE656E7-C8D6-4852-B7C6-77CCC176167F");
        public static readonly Guid VIN = new Guid("2C5DF40C-A20B-4B37-9F79-BEE619727F51");
    }
}