using System;

namespace Domain.Entities
{
    public class Artist
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; }
        public string Bio { get; private set; }

        public Artist(string name, string bio = "")
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required", nameof(name));
            Name = name;
            Bio = bio;
        }

        protected Artist() { }

        public void Update(string name, string bio)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));
            Name = name;
            Bio = bio;
        }
    }
}
