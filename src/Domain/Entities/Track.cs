using System;

namespace Domain.Entities
{
    public class Track
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid ArtistId { get; private set; }
        public string Title { get; private set; }
        public TimeSpan Duration { get; private set; }

        protected Track() { }

        public Track(Guid artistId, string title, TimeSpan duration)
        {
            ArtistId = artistId;
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Duration = duration;
        }
    }
}
