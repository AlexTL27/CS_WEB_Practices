using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class VisitEntity
    {
        public Guid Id { get; private set; }
        public Guid PersonGuid { get; private set; }
        public DateTime EntryTime { get; private set; }
        public DateTime? ExitTime { get; private set; }
        public PersonEntity? Person { get; private set; }

        public bool isActive => ExitTime == null;
        public TimeSpan? Duration => ExitTime.HasValue ? ExitTime.Value - EntryTime : null;


        private VisitEntity() { }
        public VisitEntity(Guid personGuid, DateTime? entryTime = null)
        {
            if (personGuid == Guid.Empty)
            {
                throw new ArgumentException("El Id de la persona no puede estar vacío", nameof(personGuid));
            }


            Id = Guid.NewGuid();
            PersonGuid = personGuid;
            EntryTime = entryTime ?? DateTime.UtcNow;
            ExitTime = null;
        }


        public void RegisterExitTime(DateTime? exitTime = null)
        {
            var exit = exitTime ?? DateTime.UtcNow;
            if (ExitTime != null)
            {
                throw new InvalidOperationException("La hora de salida ya ha sido registrada.");
            }
            if(exit < EntryTime)
            {
                throw new InvalidOperationException("La hora de salida no puede ser anterior a la hora de entrada.");
            }
            ExitTime = exit;
        }






    }
}
