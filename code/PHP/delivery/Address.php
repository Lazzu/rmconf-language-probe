<?php

// The PHP half of the fixture's language coverage.
//
// PHP has symbols, calls, inherits, and imports. It has no route recogniser and
// no dedicated HTTP client detector.

namespace Maxwell\Warehouse;

// A real `use` statement: the PHP import extractor reads this, and the edges
// collection asserts the resulting import edge.
use DateTimeImmutable;

/** An address a parcel is delivered to. */
class Address
{
    /** @var string */
    private string $street;

    /** An address is built from its street line. */
    public function __construct(string $street)
    {
        $this->street = $street;
    }

    /** The street line as written on the label. */
    public function street(): string
    {
        return $this->street;
    }

    /** The address rendered as one line for the courier label. */
    public function label(): string
    {
        return strtoupper($this->street());
    }
}

/** An address that must be signed for on delivery. */
class SignedAddress extends Address
{
    /** A signed address adds nothing to the address itself. */
    public function __construct(string $street)
    {
        parent::__construct($street);
    }

    /** Whether a signature is needed at this address. */
    public function requiresSignature(): bool
    {
        return true;
    }

    /** The moment a signed delivery was accepted. */
    public function signedAt(): DateTimeImmutable
    {
        return new DateTimeImmutable("now");
    }
}
