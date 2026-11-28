using System;
using System.Collections.Generic;
using System.Linq;

namespace rumiApi
{
    public class EventManager
    {
        private List<Event> _events = new List<Event>();
        private int _nextId = 1;

        public void AddEvent(string name, DateTime eventDate, int maxParticipants)
        {
            ValidateEvent(name, eventDate, maxParticipants);

            Event newEvent = new Event
            {
                Id = _nextId++,
                Name = name,
                EventDate = eventDate,
                MaxParticipants = maxParticipants
            };

            _events.Add(newEvent);
        }

        private void ValidateEvent(string name, DateTime eventDate, int maxParticipants)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidEventException("Event name cannot be empty!");
            }

            if (maxParticipants <= 0)
            {
                throw new InvalidEventException("Max participants must be greater than 0!");
            }

            if (eventDate < DateTime.Now)
            {
                throw new InvalidEventException("Event date cannot be in the past!");
            }
        }

        public List<Event> GetAllEvents()
        {
            return _events;
        }

        public Event FindEventById(int id)
        {
            Event foundEvent = _events.FirstOrDefault(e => e.Id == id);

            if (foundEvent == null)
            {
                throw new KeyNotFoundException($"Event with ID {id} not found.");
            }

            return foundEvent;
        }
    }
}