# Counterparty netting

Payment runs settle one netted figure per counterparty. Netting subtracts
what we owe a counterparty from what the counterparty owes us before any
money moves, which keeps the number of transfers down and avoids paying a
party we are also invoicing.

The sign convention matters: a positive net balance means the counterparty
owes us money, a negative one means we owe the counterparty. A zero net
balance means the two sides cancel and no payment is due.

Netting is the settlement step named `NetBalance`. Whether a payment run then
moves money at all is decided by `RequiresPayment`, which is false exactly
when the net balance is zero.
