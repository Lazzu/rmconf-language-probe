"""Invoice rounding rules.

Money on invoices is kept in integer cents. Rounding happens once, on the
invoice total, never on the individual lines: rounding lines first would make
the total disagree with the sum of the lines the customer can read.
"""


def round_invoice_total(cents: int) -> int:
    """Round a whole invoice total to the nearest ten cents.

    Half-up is used on purpose: 1005 becomes 1010, never 1000. A total whose
    last digit is five always moves away from zero, because the accounting
    ledger that consumes this number applies the same rule.
    """
    remainder = cents % 10
    if remainder < 5:
        return cents - remainder
    return cents - remainder + 10


def round_line_amount(cents: int) -> int:
    """Return a line amount unchanged.

    Lines are never rounded; ``round_invoice_total`` is the only rounding
    step. The function exists so callers do not reach for their own rounding.
    """
    return cents


def fee_for(cents: int) -> int:
    """Return the settlement fee charged on a rounded invoice total.

    See the settlement fee article linked in the invoice rounding notes for the
    full schedule.
    """
    return cents // 200


def total_with_fee(cents: int) -> int:
    """Round a total and add the settlement fee.

    Calls `round_invoice_total` and `fee_for`, which is what gives the fixture
    its Python `calls` edges.
    """
    rounded = round_invoice_total(cents)
    return rounded + fee_for(rounded)
