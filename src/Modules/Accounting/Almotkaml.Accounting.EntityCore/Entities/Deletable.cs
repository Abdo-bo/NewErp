using System;

namespace Almotkaml.Accounting.EntityCore.Entities
{
    public abstract class Deletable
    {
        public int DeletedBy { get; set; }
        public DateTime DateDeleted { get; protected set; } = DateTime.UtcNow;
    }
}
