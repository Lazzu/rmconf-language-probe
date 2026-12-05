// The warehouse UI's client for the warehouse API.
//
// Exists for the data-path test's service-topology leg: the TypeScript service
// client detector recognises `fetch` with an absolute URL, so this file is the
// code side of the warehouse-ui -> warehouse-api edge. The host must appear in
// an infrastructure declaration for the edge to be written.

/** One shipment as the API returns it. */
export interface ShipmentRow {
  id: string;
  fromWarehouse: string;
}

/** Ask the warehouse API for every shipment from one warehouse. */
export async function loadShipments(fromWarehouse: string): Promise<ShipmentRow[]> {
  const response = await fetch(
    `http://warehouse-api.warehouse.svc.cluster.local:8080/api/shipments/report?fromWarehouse=${fromWarehouse}`,
  );
  return (await response.json()) as ShipmentRow[];
}

/** Record a shipment against the warehouse API. */
export async function createShipment(id: string, fromWarehouse: string): Promise<Response> {
  return fetch("http://warehouse-api.warehouse.svc.cluster.local:8080/api/shipments");
}
