using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;

namespace StudentPortal.Tests;

/// <summary>SqlException has no public constructor, so tests create an uninitialized instance.</summary>
internal static class SqlExceptionFactory
{
    public static SqlException Create() =>
        (SqlException)RuntimeHelpers.GetUninitializedObject(typeof(SqlException));
}
