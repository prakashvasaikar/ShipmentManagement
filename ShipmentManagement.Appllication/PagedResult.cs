using System;
using System.Collections.Generic;
using System.Text;

namespace ShipmentManagement.Appllication
{
    public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
    {
        public int TotalPages =>
            (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
