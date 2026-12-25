using System;
using System.Collections.Generic;
using System.Text;

namespace TnEcoffe.Application.Abstractions;

public static class SqlFunctions
{
    public static string Unaccent(string value)
        => throw new NotSupportedException("SqlFunctions.Unaccent chỉ dùng trong truy vấn EF Core.");
}
