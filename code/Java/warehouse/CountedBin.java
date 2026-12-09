// The Java half of the fixture's language coverage.
//
// Java has symbols, calls, inherits and imports, but no route, no
// `calls_endpoint`, and no injects/references — the fixture covers exactly what
// the pipeline promises and no more.

package com.maxwell.warehouse;

/** A warehouse bin that holds stock between picks. */
public class Bin {
    private final String aisle;

    /** A bin is identified by the aisle it sits in. */
    public Bin(String aisle) {
        this.aisle = aisle;
    }

    /** The bin's label, as it appears on a pick slip. */
    public String label() {
        return "bin-" + aisle;
    }
}

/** A bin that is also counted during the nightly stock take. */
public class CountedBin extends Bin {
    private int countedUnits;

    /** A counted bin starts empty until the stock take runs. */
    public CountedBin(String aisle) {
        super(aisle);
    }

    /** Record units seen during the stock take. */
    public void count(int units) {
        countedUnits += units;
        log(label());
    }

    /** How many units the last stock take saw. */
    public int units() {
        return countedUnits;
    }

    private void log(String message) {
        System.out.println(message);
    }

    /** Report the count as it will appear on the stock sheet. */
    public String summary() {
        return label() + "=" + units();
    }
}
