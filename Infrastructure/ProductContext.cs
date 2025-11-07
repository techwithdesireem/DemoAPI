using Microsoft.Data.SqlClient;

namespace DemoAPI.Infrastructure;

public class ProductContext(IConfiguration configuration)
{    
    public SqlConnection CreateConnection()
    {
        var connectionString = configuration.GetConnectionString("ProductContext");
        return new SqlConnection(connectionString);
    }
}