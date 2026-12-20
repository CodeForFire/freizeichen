# Privacy / Datenschutz

*Deutsch unten.*

Freizeichen is a desktop program that dials a phone number from a `tel:` link on a phone
connected to the computer over Bluetooth. It has no server, no account, no telemetry, no
analytics, no crash reporting and no network code of its own. Nothing leaves the computer except
the dial command to the phone the user has chosen.

## What Freizeichen handles

- **The phone number** in the `tel:` link the operating system passes to it when a link is
  clicked. Freizeichen shows it in its confirmation window and holds it in memory only.
- **Its settings**: the serial port of the phone's Bluetooth service, the home country code and
  an optional outside-line prefix (Amtsholung).

## What is stored, and where

Only the settings, in one file in the user's profile:

- Windows: `%APPDATA%\Freizeichen\settings.json`
- macOS: `~/Library/Application Support/Freizeichen/settings.json`
- Linux: `$XDG_CONFIG_HOME/Freizeichen/settings.json` (usually `~/.config/Freizeichen/`)

Freizeichen does **not** log, store or keep a history of the numbers it dials. A number is gone
when its window closes.

## What crosses Bluetooth

Only after the user confirms a number in the window, Freizeichen opens the Bluetooth serial
connection (Serial Port Profile) to the phone the user selected in its settings and sends two
commands: `AT`, then `ATD` followed by the number to dial — digits only, with at most a leading
`+` and the outside-line prefix, if one is set. It then closes the connection. Nothing is sent to
any other device and nothing is sent without that confirmation.

The phone then places the call over its telephone line, as if the number had been typed on it.
The phone, its base station and the telephone provider may record the call (for example in the
phone's redial or call list, or the provider's call records) under their own rules; Freizeichen
has no control over that.

## Retention, deletion and control

- The number is never persisted, so there is nothing to delete.
- To delete the settings, delete the folder named above; uninstalling Freizeichen does not touch
  files in the user's profile.
- To stop Freizeichen from handling `tel:` links, choose another default app for `tel:` in the
  operating system's settings, or uninstall Freizeichen.

## Contact

Questions about this statement: <https://github.com/CodeForFire/freizeichen/issues>.

---

## Datenschutz (Deutsch)

Freizeichen wählt eine Nummer aus einem `tel:`-Link über ein per Bluetooth verbundenes Telefon.
Es gibt keinen Server, kein Konto, keine Telemetrie, keine Nutzungsstatistik, keine
Absturzberichte und keinen eigenen Netzwerkzugriff.

- **Die Telefonnummer** aus dem Link wird im Wählfenster angezeigt und nur im Arbeitsspeicher
  gehalten. Freizeichen protokolliert, speichert und merkt sich gewählte Nummern **nicht**.
- **Gespeichert** werden nur die Einstellungen (Port, Ländervorwahl, Amtsholung) in
  `settings.json` im Benutzerprofil (Pfade siehe oben). Zum Löschen den Ordner `Freizeichen`
  löschen; die Deinstallation lässt ihn stehen.
- **Über Bluetooth** gehen erst nach der Bestätigung im Fenster und nur an das in den
  Einstellungen gewählte Telefon die Befehle `AT` und `ATD` mit der Nummer – nur Ziffern,
  höchstens ein führendes `+` und die Amtsholung.
- Telefon, Basis und Telefonanbieter können den Anruf nach ihren eigenen Regeln festhalten (zum
  Beispiel in der Wahlwiederholung); darauf hat Freizeichen keinen Einfluss.
- Wer Freizeichen nicht mehr für `tel:`-Links nutzen will, wählt in den Systemeinstellungen ein
  anderes Standardprogramm für `tel:` oder deinstalliert Freizeichen.
