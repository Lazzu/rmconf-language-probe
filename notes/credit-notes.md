# Credit notes

A credit note returns money to a customer. Notes are settled against the
customer's open invoices oldest first, never against a paid invoice and never
split to cover more invoices than the credit reaches.

`Allocate` on the credit note allocator returns how much of the credit was
actually used, so the operator can see the unallocated remainder before the
credit is banked.
