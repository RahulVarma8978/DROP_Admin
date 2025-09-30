using MediatR;

namespace CPPA.Application.Common.CQRS.Consumer
{
    public class UpdateDeletionStatusCommand : IRequest<bool>
    {
        public Guid ItemId { get; set; }
        public Guid DeletionStatusId { get; set; }
        public string EntityType { get; set; }

        public UpdateDeletionStatusCommand(Guid itemId, Guid deletionStatusId, string entityType)
        {
            ItemId = itemId;
            DeletionStatusId = deletionStatusId;
            EntityType = entityType;
        }
    }
}