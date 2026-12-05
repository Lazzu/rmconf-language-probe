namespace MaxwellFixture.Api;

/// <summary>
/// The warehouse service's HTTP surface.
/// </summary>
/// <remarks>
/// This file exists for the data-path test. A forward journey from a route
/// expands the *readers* of a table it reaches, so the controller both writes a
/// table and reads it back — a write alone would stop the chain at the table.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
public sealed class ShipmentsController : ControllerBase
{
    /// <summary>Record a shipment that has moved between warehouses.</summary>
    [HttpPost]
    public IActionResult Create(Guid id, string fromWarehouse)
    {
        Execute("INSERT INTO shipments (id, from_warehouse) VALUES ('" + id + "', '" + fromWarehouse + "')");
        return Ok();
    }

    /// <summary>Report every shipment that started in one warehouse.</summary>
    [HttpGet("report")]
    public IActionResult Report(string fromWarehouse)
    {
        var rows = Execute("SELECT * FROM shipments WHERE from_warehouse = '" + fromWarehouse + "'");
        return Ok(rows);
    }

    /// <summary>
    /// Open a connection to the warehouse database.
    /// </summary>
    /// <remarks>
    /// Exists for the data-path test. The C# data-store detector recognises
    /// <c>new NpgsqlConnection({connection string})</c>, so this file is the
    /// code side of the warehouse-api -> warehouse-db edge. The literal is
    /// repeated here rather than read from configuration because the detector
    /// needs a resolvable value in the same expression.
    /// </remarks>
    private static string OpenConnection()
    {
        var connection = new NpgsqlConnection(
            "postgres://warehouse:secret@warehouse-db.warehouse.svc.cluster.local:5432/warehouse");
        return connection.ConnectionString;
    }

    private static string Execute(string sql)
    {
        OpenConnection();
        return sql;
    }
}
