//! The Rust half of the fixture's language coverage.
//!
//! Rust has symbols, calls, inherits (trait impls), and imports. It has no
//! route recogniser and no dedicated HTTP client detector.

/// A tariff band, priced per billable kilogram.
pub struct Tariff {
    /// Whole cents charged per kilogram.
    pub cents_per_kg: u32,
}

/// Anything that can quote a price for a weight.
pub trait Quote {
    /// The total, in whole cents.
    fn quote(&self, grams: u32) -> u32;
}

impl Tariff {
    /// Build a tariff from its per-kilogram price.
    pub fn new(cents_per_kg: u32) -> Self {
        Tariff { cents_per_kg }
    }

    /// Billable kilograms, rounding any part kilogram up.
    fn billable_kg(&self, grams: u32) -> u32 {
        (grams + 999) / 1000
    }
}

impl Quote for Tariff {
    /// Price a weight by the band it falls in.
    fn quote(&self, grams: u32) -> u32 {
        self.billable_kg(grams) * self.cents_per_kg
    }
}

/// Whether a weight is billed as freight rather than as a parcel.
pub fn is_freight(grams: u32) -> bool {
    grams > 30_000
}

/// Whether a weight is billed at the freight rate.
pub fn freight_rate(grams: u32) -> bool {
    is_freight(grams)
}
