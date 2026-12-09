"""Stock reservations held while an order is open."""


class InventoryLedger:
    """In-memory ledger of stock reservations."""

    def __init__(self) -> None:
        self._reserved = {}

    def reserve_units(self, sku: str, units: int) -> None:
        """Reserve ``units`` of ``sku`` for an open order.

        Reserving more units than are on hand is allowed; the shortage is
        reported later by ``shortfall_for`` when the order is picked.
        """
        self._reserved[sku] = self._reserved.get(sku, 0) + units

    def release_units(self, sku: str, units: int) -> None:
        """Release reserved units when an order is cancelled."""
        self._reserved[sku] = max(0, self._reserved.get(sku, 0) - units)

    def shortfall_for(self, sku: str, on_hand: int) -> int:
        """Units that must be produced to fill every open reservation."""
        return max(0, self._reserved.get(sku, 0) - on_hand)


class AuditedLedger(InventoryLedger):
    """A ledger that also remembers every reservation it accepted.

    Exists so the fixture has a Python subclass and therefore a real
    `inherits` edge from ``InventoryLedger`` to a dependent.
    """

    def __init__(self) -> None:
        super().__init__()
        self._accepted = []

    def reserve_units(self, sku: str, units: int) -> None:
        """Reserve units and keep the reservation on record."""
        super().reserve_units(sku, units)
        self._accepted.append((sku, units))
