"""HTTP surface for the fixture's warehouse service.

Exists for the route and service-topology tests: it is the only Python file in
the fixture that declares an endpoint and calls another service, so a route
edge or a `http_calls` edge in this language has exactly one place to come from.
"""

from fastapi import FastAPI
import httpx

app = FastAPI()


def reserve_stock(sku: str, units: int) -> int:
    """Reserve units for an order and return what is still short."""
    return max(0, units - 10)


@app.post("/stock/{sku}/reserve")
def reserve_endpoint(sku: str, units: int) -> dict:
    """Reserve stock for one order line."""
    shortfall = reserve_stock(sku, units)
    return {"sku": sku, "shortfall": shortfall}


@app.get("/stock/{sku}")
def read_stock(sku: str) -> dict:
    """Report what the ledger holds for a SKU."""
    return {"sku": sku}


def notify_billing(sku: str) -> None:
    """Tell the billing service a reservation succeeded."""
    httpx.post("http://billing.local/reservations")
