# Hardware at the till (payment terminal + cash drawer)

The browser never talks to a device. The POS UI calls this local ASP.NET Core service, which owns
the drivers, the settings file and the audit trail. `HardwareSettingsStore` reads
`hardware-settings.json` from the content root; `HardwareEventLog` appends to
`hardware-events.jsonl` (no card numbers, no patient data).

## Endpoints (JWT required; settings require an admin)

| Method | Path | Purpose |
|---|---|---|
| GET | `/Hardware/Status` | Configured terminal/drawer kinds |
| GET | `/Hardware/Settings` | Full settings object (same shape as the React form) |
| PUT | `/Hardware/Settings` | Save settings (admin) |
| POST | `/Hardware/OpenDrawer` | Pulse the drawer `{ reason }` |
| POST | `/Hardware/TerminalSale` | Charge one card tender `{ amount, currency, reference, cardNetwork }` |
| POST | `/Hardware/TerminalCancel` | Reverse an approved tender `{ reference }` |
| GET | `/Hardware/TerminalStatus?reference=` | Status of a terminal transaction |

`reference` is the idempotency key (`<invoiceNo>-<tenderIndex>`): a retry returns the first answer
instead of charging twice.

## Implemented drivers

- **Cash drawer**
  - `printer`: ESC/POS kick (`ESC p m t1 t2`) sent raw to a Windows print queue, or to
    `host:port` for a network printer.
  - `mock`: logs the pulse for testing.
  - `relay`: returns **501** - the USB relay driver is not installed.
- **Payment terminal**
  - `mock`: approves after a short delay, keeps a journal in memory, supports cancel/status and
    first-answer-wins retries.
  - `tcp` / `serial` / `cloud`: return **501** on purpose. A vendor protocol must not be guessed;
    implement `PaymentTerminal.SaleAsync` for the real device from its integration manual/SDK.

## Adding a real terminal

1. Implement the vendor protocol inside `PaymentTerminal` (or a class it dispatches to), keeping
   `TerminalResult` as the boundary.
2. Map vendor decline/timeout codes to `approved: false` plus a cashier-readable `message`.
3. Keep the idempotency key: query the terminal journal on timeout before retrying.
4. Rebuild (`dotnet build`) and restart the service.
