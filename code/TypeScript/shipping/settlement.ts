// The TypeScript half of the fixture's language coverage, and the only file in
// the fixture that produces a `calls_endpoint` edge: route calls are detected
// from `fetch`/`axios` with a literal path, and from no other language.

import axios from "axios";

/** A shipment that has moved from one warehouse to another. */
export interface Shipment {
  id: string;
  fromWarehouse: string;
  toWarehouse: string;
}

/**
 * Base class for anything that settles a shipment.
 *
 * Exists so the fixture has an `inherits` edge in this language.
 */
export class ShipmentActor {
  protected readonly label: string;

  constructor(label: string) {
    this.label = label;
  }

  /** Record that the actor has touched a shipment. */
  record(shipment: Shipment): string {
    return `${this.label}:${shipment.id}`;
  }
}

/** Settles a shipment by writing it back to the warehouse service. */
export class SettlementActor extends ShipmentActor {
  /** Post the settled shipment to the warehouse of record. */
  async settle(shipment: Shipment): Promise<Response> {
    this.record(shipment);
    return fetch("http://warehouse.local/shipments/settle");
  }

  /** Ask the reporting service for the settled total. */
  async total(): Promise<unknown> {
    const response = await axios.get("http://warehouse.local/shipments/total");
    return response.data;
  }
}

/** Round a shipment weight up to whole kilograms. */
export function ceilKilograms(grams: number): number {
  return Math.ceil(grams / 1000);
}

/** Whether a shipment is heavier than the courier's limit. */
export function exceedsLimit(grams: number): boolean {
  return ceilKilograms(grams) > LIMIT_KG;
}

/** The courier's per-parcel limit, in kilograms. */
export const LIMIT_KG = 30;
