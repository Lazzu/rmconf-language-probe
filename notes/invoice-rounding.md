# Invoice rounding

Invoice totals are rounded to the nearest ten cents when the invoice is
produced. Thresholds such as "round invoice total to the nearest ten cents"
are applied to the invoice, not to its lines.

`round_invoice_total` implements the rule: a remainder of five or more rounds
away from zero, so 1005 becomes 1010. The accounting ledger that consumes the
number applies the same half-up rule, which is why the boundary is not
configurable.

Lines are never rounded. `round_line_amount` returns its input unchanged so
that no caller invents a second rounding step, and the printed total always
equals the sum of the printed lines after the single total-level rounding.

Rounding never happens more than once. Rounding an already rounded total is
harmless but pointless, and rounding a line before summing changes the answer.

## Settlement fees

A settlement fee is charged on the rounded total by `fee_for`, and the full
schedule is published in the separate settlement fees article. The article is
at https://docs.example.invalid/settlement-fees and is re-read on every full
index, so it is the fixture's example of documentation that lives outside this
repository.
