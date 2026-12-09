// Package settlement nets opposing balances before payment runs.
package settlement

import "net/http"

// NetBalance nets the receivable and payable balances of one counterparty.
// The result is positive when the counterparty owes us money and negative
// when we owe the counterparty; a zero result means the two sides cancel and
// no payment is due.
func NetBalance(receivable, payable int64) int64 {
	return receivable - payable
}

// RequiresPayment reports whether a netted balance moves money at all.
func RequiresPayment(netBalance int64) bool {
	return netBalance != 0
}

// PostNetting tells the ledger service that a counterparty was netted.
//
// The detector recognises the `http.Get` package verb, but the URL here is a
// concatenation rather than a literal, so this call site does not by itself
// produce a resolvable service edge. The file exists so a Go call site is
// present at all; a fixture that needed the edge would use a bare literal.
func PostNetting(counterparty string) error {
	_, err := http.Get("http://ledger.local/netting/" + counterparty)
	return err
}

// Settle reports whether a payment run has anything to do for a counterparty.
// It calls RequiresPayment, which gives the fixture's Go `calls` edge.
func Settle(receivable, payable int64) bool {
	return RequiresPayment(NetBalance(receivable, payable))
}
