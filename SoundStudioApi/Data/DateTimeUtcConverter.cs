using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SoundStudioApi.Data{
    public class DateTimeUtcConverter : ValueConverter<DateTime, DateTime>
    {
        public DateTimeUtcConverter() : base(
            v => v.ToUniversalTime(),       // в базу
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)) // из базы
            { }
    }
}