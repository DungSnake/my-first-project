using System.Data;
using Dapper;

namespace Server.Infrastructure;

public class DateTimeOffsetHandler : SqlMapper.TypeHandler<DateTimeOffset>
{
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    public override DateTimeOffset Parse(object value) =>
        new(DateTime.SpecifyKind((DateTime)value, DateTimeKind.Unspecified), VietnamOffset);

    public override void SetValue(IDbDataParameter parameter, DateTimeOffset value) =>
        parameter.Value = DateTime.SpecifyKind(value.ToOffset(VietnamOffset).DateTime, DateTimeKind.Unspecified);
}