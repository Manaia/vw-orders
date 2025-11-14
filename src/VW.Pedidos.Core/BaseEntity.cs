namespace VW.Pedidos.Core
{
    public abstract class BaseEntity
    {
        protected BaseEntity()
        {
        }

        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; } = null;

        public void SetId(Guid id)
        {
            Id = id;
        }

        public void SetCreatedAt(DateTime createdAt)
        {
            CreatedAt = createdAt;
        }

        public void SetUpdatedAt(DateTime updatedAt)
        {
            UpdatedAt = updatedAt;
        }
    }
}