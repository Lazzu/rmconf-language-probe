# Stock reservations

An open order holds stock in a reservation ledger rather than removing units
from on-hand stock. Two orders can therefore reserve the same unit, and the
shortage is only discovered when the orders are picked.

`reserve_units` adds to the ledger, `release_units` takes units back when an
order is cancelled, and `shortfall_for` reports how many units must be
produced to fill every open reservation against the stock currently on hand.

Cancelling is always safe: releasing more units than are reserved leaves the
reservation at zero rather than going negative.
