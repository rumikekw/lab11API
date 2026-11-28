using System;

namespace rumiApi
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime EventDate { get; set; }
        public int MaxParticipants { get; set; }
    }
}