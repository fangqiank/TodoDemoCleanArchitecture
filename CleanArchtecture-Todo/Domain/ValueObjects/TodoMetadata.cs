namespace CleanArchtecture_Todo.Domain.ValueObjects
{
    public record TodoMetadata
    {
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
        public DateTime? CompletedAt { get; init; }
        public int Version { get; init; }

        private TodoMetadata() { }

        public static TodoMetadata CreateNew()
        {
            return new TodoMetadata
            {
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Version = 1
            };
        }

        public static TodoMetadata Default()
        {
            return new TodoMetadata
            {
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Version = 1
            };
        }

        public TodoMetadata WithUpdatedAt()
        {
            return this with
            {
                UpdatedAt = DateTime.UtcNow,
                Version = Version + 1
            };
        }

        public TodoMetadata WithCompletedAt()
        {
            return this with
            {
                CompletedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Version = Version + 1
            };
        }
    }
}
