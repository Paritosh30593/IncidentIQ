using Microsoft.Data.SqlClient;

namespace IC.Integration;

public class SqlAuthenticationTests
{
    [Theory]
    [InlineData(SqlAuthenticationMethod.ActiveDirectoryDefault)]
    [InlineData(SqlAuthenticationMethod.ActiveDirectoryManagedIdentity)]
    public void AzureSqlAuthenticationProviderIsAvailable(SqlAuthenticationMethod method)
    {
        Assert.NotNull(SqlAuthenticationProvider.GetProvider(method));
    }
}
