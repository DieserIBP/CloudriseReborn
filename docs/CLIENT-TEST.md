# Client-Testplan

Stand: 27.12.2026. Grundlage: bereinigter `main` auf GitHub (einschließlich der Housing-Korrekturen). Dieser Plan ist zum Abhaken am echten Spiel gedacht, nicht als Bestätigung, dass die Punkte funktionieren.

## 0. Vor dem Test

- [ ] Spiel und eigener Server ordentlich beenden. Im Hauptordner `git status --short --branch` prüfen. Bei fremden Änderungen anhalten, nichts verwerfen.
- [ ] **Bei jeder Arbeitskopie aus der Zeit vor der Historienbereinigung:** Erst lokal sichern und frisch klonen, nicht pullen oder zusammenführen. `data/` mit den Spielerständen nach Serverende in die neue Kopie übernehmen. Keine alten Commits pushen. In einer bereits frisch geklonten Arbeitskopie den Stand mit `git pull --ff-only origin main` holen, danach `git log -1 --oneline`.
- [ ] Bei ausgeschaltetem Server eine Sicherung von `data/` außerhalb des Arbeitsordners anlegen (insbesondere `players.db`, Shop- und Server-Einstellungen). Version 15 der Datenbank enthält Housing. Die echten Figuren nicht für destruktive Tests verwenden.
- [ ] `dotnet build server -c Release`, danach `dotnet run -c Release --project server -- --selftest`. Alle acht Teile müssen bestehen. Bei einer neueren Test-Datenbank in `%TEMP%\cloudrise-none` einen neuen TEMP-Ordner für den Selbsttest verwenden, nicht die Spielerdaten löschen.
- [ ] `start.cmd -Account TestA`; für einen zweiten Client noch einmal `start.cmd -Account TestB`. Zwei verschiedene Testkonten und Figuren anlegen (für Housing zwei Konten, nicht nur zwei Figuren desselben Kontos). Standardbetrieb bleibt lokal; alle Konten sind hier Verwalter. Die Rollenprüfung später separat mit einem normalen Konto durchführen.
- [ ] Für jeden Fehler Testnummer, Klasse, Karte, Schritte, erwartetes und tatsächliches Verhalten, Uhrzeit und die relevanten neuen Zeilen aus `data/server.log` und `<Spielordner>/bin64/gujianol.log` notieren. Keine Kontodaten, Tickets, vollständigen Logs oder Client-Dateien öffentlich teilen.

Befehle unten im Spielchat eingeben, nicht in PowerShell. `!help` listet sie, [COMMANDS.md](COMMANDS.md) beschreibt sie. Verwalterbefehle bereiten nur den Test vor, die eigentliche Funktion über die Spieloberfläche auslösen. Wo keine genaue Position angegeben ist, Händler/Verwalter nahe dem Reisepunkt suchen. Ein nicht erreichbarer NPC ist selbst ein Testergebnis.

## 1. Housing (höchste Priorität)

Nachtest H01 am 28.12.2026 mit Eigenschaft 242 auf Planet 101, Insel 1. Auf dem leeren Grundstück nach über 20 Sekunden vom Rand über die Mitte hinaus gelaufen. Auch die Landung nach einem Sprung in der Mitte funktioniert. Keine Rücksetzung. Bei H03 den Übergang zum Teich und zu begehbaren Bauteilen gesondert prüfen.

Vorbereitung: `!money 300000`, `!home`, zum Verwalter (NPC 11402). Nach Grundstückskauf erneut `!home`.

- [ ] H01: Karte 4001 lädt, Figur steht auf dem Boden, Verwalter/Portal sind erreichbar, Kauffenster öffnet und schließt. Grundstück wählen, Preis und Silber vergleichen, Inselname sichtbar, umbenennen.
- [ ] H02: Auf der Insel `!home resources`, `!home furniture`, `!home recipes`. Tafel (11384), Werkbank, Lager, Feld und Werkstätten erreichbar; Fenster öffnen und schließen.
- [ ] H03: Möbel setzen, drehen, verschieben, entfernen; ein Stück auf ein anderes stellen, Unterteil entfernen, Rückgabe ins Lager prüfen. Teich anlegen/entfernen. Ungültige Platzierung oder fehlender Besitz darf keine Möbel erzeugen.
- [ ] H04: Bauplan speichern, ändern und laden; Vorlage speichern und einsetzen. Prüfen, ob Positionen/Drehungen stimmen und die Kosten/Bestände korrekt sind.
- [ ] H05: Feld und Lagerstätte bestellen, gießen, `!home grow`, ernten. Material vorher/nachher vergleichen. Werkstatt ausbauen, Rezept lernen und Möbel herstellen.
- [ ] H06: Türen und Lampen schalten, hinsetzen/aufstehen. `!leave`, dann `!home`: Möbel, Hausname, Ressourcen, Ausbau und Erntezustand bleiben. Dasselbe nach einem geordneten Neustart prüfen.
- [ ] H07 (2 Clients): B besucht A, sieht Änderungen live, darf zunächst nicht bauen. A gibt B Rechte, B baut, A entzieht Rechte und B kann nicht mehr ändern. Besuch sperren/wieder erlauben. Andere Konten dürfen nicht versehentlich das Haus verändern.
- [ ] H08 (zuletzt, Wegwerfhaus): umziehen, Rückgabe, erneut kaufen (erwartet 50000 Silber statt 200000 beim ersten Kauf). Prüfen, dass weder fremdes Haus noch Möbel verloren gehen.

Log: `HOMESYSTEM`, `home`, `Building message … is not possible`. Möbel als handelbare Gegenstände, Essenzen 1–5, Nachrichtenbrett, Figuren im Haus und Haus-Geld sind bekannte Lücken.

## 2. Bewegung, Kampf und Fähigkeiten

- [ ] K01: Auf Karte 2 normal bewegen, Sprint (G oder zweimal vorwärts), springen und in der Luft Shift für langsames Fallen. Sprint bleibt an, Doppelsprung/Ausweichen funktionieren weiterhin. Auf Karte 5 auch die erste Quest an der Mauer: Video, Musik, Steuerung danach.
- [ ] K02: Reittier auf Karte 2 benutzen, `!fly on`, Leertaste zum Abheben (ggf. halten), Höhe ändern, Boost mit zweimal vorwärts oder Shift nach vorn, Ausdauer, Landen, Absteigen. B sieht Flug/Boost auch beim späteren Hinzukommen. Karte 5 verbietet Flug.
- [ ] K03: Karte 2 oder 5, `!enemy` (oder Gegner der Welt angreifen). Verschiedene Angriffe, Animationen, Schadenszahlen, Bereich verlassen, bevor Treffer kommt; nach Flucht kehrt Gegner geheilt zurück.
- [ ] K04: Fähigkeiten mit Schild (z. B. Klasse 0: 1013069, Klasse 1: 1022007, Klasse 3: 1043055), Gift/Schaden und Heilung über Zeit; Schildanzeige, Absorb und Zahlen prüfen. Qi, Klassenpunkte, Ladungen, Abklingzeiten und Kosten beobachten. Log auf falsche `Rule: not enough qi`-Meldungen prüfen.
- [ ] K05: Fähigkeitsbuch: Kampfart wechseln, gewählte Fähigkeiten und Glyphen je Kampfart setzen, alle fünf Konfigurationen und Maustasten ausprobieren, erneut anmelden. Kontrolle am Kampf (Kosten, Abklingzeit oder Schaden der Auswahl vergleichen). Barde, Fox Mage und Spirit Warrior wurden teilweise bereits gesehen; die anderen Klassen sind noch offen.
- [ ] K06: Fähigkeiten mit der Maus auf Schnellleisten ziehen, wechseln/löschen, Gegenstand auf Leiste ziehen. HUD/Chatreiter, Schnellleisten nach Kartenwechsel und Neustart kontrollieren.
- [ ] K07: Sterben bzw. Systemmenü Unstuck/Festgesteckt: Wiederbelebungsfenster erscheint, am Ort wiederbeleben, Reisepunkt wählen, einmal 60 Sekunden abwarten. Steuerung, volle LP, Sperrzeit für Wiederbelebung am Ort. Gegenstände und Position stimmen danach.
- [ ] K08 (2 Clients): Heilfähigkeit auf B, Schadens-/Heilzahlen und Ziel des Ziels prüfen; Drehen im Stand, Sprungende/Landeplatz, Bewegungen und Buffs beim Wiedersehen, Sichtgrenzen (ca. 100/120 m). Gesten unter Skills > Emotion, Hinsetzen/Laufen und Schere-Stein-Papier-Einladung/Annahme/Ablauf.

Logs: `skill`, `action`, `passive`, `shield`, `target`, `Rule:`, `actor already freed`.

## 3. Dungeons, Gruppensuche, Bosse und Beute

- [ ] D01: `!level 40`, `!dungeon 1028`. Portal ansprechen, Schwierigkeit wählen, eintreten; Karte, Boden, NPCs/Gegner, Ende/Weiterportal prüfen. Wenn Eingang nicht funktioniert, separat `!dungeon 1028 1` versuchen.
- [ ] D02: Gruppen gewöhnlicher Gegner vor Bossen: passende Position, keine Wände/Luft, Gruppengröße und Stärke, Gegner besiegen und Weiterweg testen.
- [ ] D03: Boss bekämpfen, Animationen, Bereiche, Zielwechsel, stärkere Angriffe bei halben LP/schnellere unter 30 %, Beute und Erfahrung. Eine weitere Schwierigkeit vergleichen. `!boss` listet Weltbosse; `!boss 23` führt zu einem auf Karte 6, Boden/Kampf/Belohnung prüfen.
- [ ] D04: `!leave`, Tod im Dungeon mit drittem Ausgangsknopf, Wiederbetreten/Zurücksetzen, Abmelden oder Neustart: Ankunft an sicherem Ort. Zwei nicht gruppierte Figuren im gleichen Dungeon dürfen einander nicht sehen; in einer Gruppe schon.
- [ ] D05 (2 Clients): Server beenden, in `data/server.json` unter `dungeons` vorübergehend `"finderPlayers": 2` setzen (andere Einstellungen erhalten; 1 erlaubt Einzeltest). Neu starten, beide `!level 40` und `!dungeon 1028`, zweite Schwierigkeit (erste bietet keine Suche), getrennt anmelden und Rollen wählen. Wartefenster, Namen/Rollen, beidseitige Annahme, gemeinsamer Eintritt, auch Ablehnung/Timeout und Anmeldung als bestehende Gruppe.
- [ ] D06 (2 Clients): Vorübergehend in `data/loot.json` die Chance von `common` auf 100 setzen. Gegner ab Stufe 5 besiegen, Beute in Tasche/Chat, volle Tasche. In einer Gruppe „Bedarf“ und Güte Grau wählen: Würfel-/Zuteilfenster, Bedarf/Gier/Passen, Zeitbalken, Verteilung genau einmal. Auch „Leiter verteilt“ und „Jeder für sich“ probieren. Geld, Erfahrung und Questfortschritt vergleichen.
- [ ] D07: Testwerte in beiden Konfigurationsdateien zurückstellen, gegebenenfalls Server geordnet neu starten.

Logs: `dungeon`, `scene`, `queue`, `drop`, `skill`. Fehlende Dungeon-Eingänge/Begleiter/Sperrzeiten, manche Boss-Abläufe und Auffüllen laufender Gruppen sind bekannte Lücken.

## 4. Berufe und Ausrüstung

- [ ] B01: `!map 3006` (Fox-Mage-Start). Sammelpunkte, Handwerkstisch und Lehrer am Reisepunkt suchen; Ladebalken, Rohstoff in Tasche, Umwandlung in Materialtasche, Lehrermenü; beim Sammeln/Herstellen weggehen und volle Tasche testen.
- [ ] B02: `!learn 6012`, `!material 4011 10`, `!material 2021 10`, `!money 5000`; am Handwerkstisch herstellen, Material und Ergebnis vergleichen. Veredeln und gelernte Rezepte nach Anmeldung kontrollieren.
- [ ] B03: Berufsfenster, Stufenbalken und Materialgrenze prüfen, `!life 11`, herstellen, Aufstieg beobachten. Lebensmittelhändler: Rezeptrollen kaufen und per Rechtsklick lernen, am Herd eine und mehrere Portionen nach Rezept kochen (Zutaten/Brennstoff vergleichen). Einige Kochrezepte sind bereits am Client bestätigt.
- [ ] B04: `!level 73`, `!kit`; ggf. bessere Waffe anlegen. Verstärkungsfenster öffnen, Material und Silber vorher/nachher vergleichen; Balken endet, Stufe und grüner Zuwachs steigen. Verzauberung benutzen, Werte am Gegenstand prüfen.
- [ ] B05: `!wear 50`, Händler -> Reparieren/Alles reparieren; Symbol, angezeigter und abgezogener Preis, Attribute. Aufwertung bleibt bei erneutem Anmelden erhalten. Ungebundene geeignete Stücke mit Zustand testweise per Handel/Post/Auktion weitergeben, sofern erlaubt.
- [ ] B06: Tasche/Bank: Stapeln, teilen, verschieben, sortieren, Gegenstände wegwerfen, Sets umbenennen/wechseln, volle Tasche. Nur entbehrliche Testware.

Edelsteine/Fassungen, Verfeinern und Bestimmen gehören noch nicht zum fertigen Main-Stand. Diese nicht als fehlgeschlagene Client-Tests werten.

## 5. Freunde, Post, Auktion, Gilden und Gruppen (2 Clients)

A und B auf demselben Server, zunächst gleiche Karte/gleicher Reisepunkt. Für Tests mit Geld/Gegenständen nur Testcharaktere verwenden.

- [ ] S01: Freundessuche, Anfrage, ablehnen/erneut anfragen/annehmen, Liste mit Name, Stufe, Karte, online/abgemeldet, Stufenänderung von B live. Entfernen, ignorieren, danach Chat/Flüstern/Einladung/Handel blockiert, Ignorieren aufheben. Abgemeldet erneut prüfen.
- [ ] S02: Boten nahe den Händlern öffnen, Brief an B (Text, Gegenstand, Silber), B nimmt einzeln bzw. alles, prüft Restzeit und Bestände, keine doppelte Entnahme. Nachnahme bezahlen, ohne Silber abweisen, mit vollem Inventar nichts verlieren, Brief zurücksenden/löschen, B abgemeldet anschreiben; `!gift ID COUNT NAME` mit einem gültigen entbehrlichen Testgegenstand prüfen.
- [ ] S03: Auktionator nahe den Händlern: suchen, Kategorien/Qualität/Sortierung, Angebot einstellen, Pfand abgezogen, B bietet/kauft sofort, Post kommt an. Zurückziehen und (wenn testbar) Ablauf, Rückgabe, Silber/Gebühren vergleichen.
- [ ] S04: Gildenverwalter bei Händlern finden, gründen, B einladen/annehmen, Bewerbung, Liste, Gildenname über dem Kopf, Chat, Notizen/Ränge/Rechte, Leitung übergeben, Austritt; Auflösung erst ganz am Ende mit leerer Testgilde.
- [ ] S05: `!guild exp 100000`, `!guild tokens 1000`: Gildenstufe, Marken, Tageserfahrung, Fähigkeiten und Aufgaben mit Zähler/Boni, `!npc 7753` zur Gildentruhe. Ein-/auslagern, teilen/stapeln, zweite Figur sieht Änderung, Rechte je Seite/Rang beachten. Ggf. Fähigkeit 113: bei Reparatur 10 % weniger Abzug (Anzeige bleibt voller Preis). Gildenbank nach Neustart kontrollieren.
- [ ] S06: Gruppen Bitte um Aufnahme, ablehnen/annehmen, Bereitschaft, Plätze, Leitung, Austritt, Gruppenchat, Standort auf Karte, Beute wie D06. Handel: Anfrage, ablehnen/abbrechen, Gegenstand vom Angebot nehmen, Abstand/Kartenwechsel/Abmelden und volle Tasche, gebundene Ware abweisen; kein Geld oder Gegenstand darf verschwinden.
- [ ] S07: Kartenchat, Weltchat, Flüstern, Namensdopplung (mit entbehrlichen Figuren), Fehlermeldung. Charakter löschen nur bei eigener entbehrlicher Testfigur, dann Liste/erneutes Anmelden prüfen.

Logs: `guild`, `mail`, `auction`, `friend`, `Rule:`. Sonderfunktionen (Freundesnotizen, Meister/Schüler, Gildenland usw.) siehe bekannte Lücken in [STAND.md](STAND.md).

## 6. Welt, Quests, Shop und Persistenz

- [ ] W01: Neue Figuren mehrerer Klassen erstellen; Startkarten/Startquest kontrollieren (6, 7, 9 Karte 3006, Klasse 8 Ausweichstart Karte 5). Erste Quest samt Video/Ton/Steuerung. Quests mit Gesprächen, Gegenständen, Zählern, Ortszielen, Gegnern und eigenen Schritten, automatisch beginnende/abgebbare Quests stichprobenartig. [QUESTS.md](QUESTS.md) beschreibt die Grenzen.
- [ ] W02: Reisepunkte über die Karte (nicht nur `!map`), Minimap an Teilkartengrenzen, NPCs aus Gesprächsszenen und zugewiesenen Gebieten; per `!npc ID` aus eigener `data/content/quests.json` (Herkunft `talk`, `camera`, `area`) Stichprobe. NPC 5597 zu Fuß erreichbar? Gegner/Objekte auf dem Boden?
- [ ] W03: Kleidung, Frisur, Umhang, Waffe und Mounts kaufen, im Kleiderschrank an-/ausziehen, Vorschau in Charakterauswahl, zweiter Spieler sieht Aussehen. Kontowechsel/zweite Figur: Besitzer/Guthaben stimmen, fremdes Konto erhält nichts. Angebote und Neustart prüfen.
- [ ] W04: Shopverwaltung „Settings“: Testbanner einschalten, Bild hochladen/anzeigen, neu anmelden und anklicken (Vorschau der Ware), anderes Bild abschalten. Preise ändern und im Spiel beobachten, Startguthaben nur für neues Konto. Danach Einstellungen wiederherstellen.
- [ ] W05: Launcher „This PC“ und Link „Manage shop“; Einstellungen, Charakterspeicherung, Position, Tasche, Ausrüstung, Fähigkeitenbuch, Geld, Shop und Housing nach geordnetem Neustart erhalten. Einstellungen / Testdaten nicht mit echten Konten verwechseln.
- [ ] W06: Nach Spielstart mit Verwalterbefehlen (nur Testkonten) `!help`, `!who`, `!where`, `!tp`, `!summon`, `!announce`, `!kick` prüfen. Sperren/Entsperren nur mit Wegwerfkonto in Passwortmodus; nicht das letzte Verwalterkonto sperren.

## 7. Passwortbetrieb, LAN/Internet und fremder Rechner

Separater Termin, kein Port-/Firewall-Umbau für einen lokalen Test. Erst eine Sicherung anlegen und den vorherigen Server beenden. [SETUP.de.md](SETUP.de.md) und [HOSTING.de.md](HOSTING.de.md) beachten.

- [ ] N01: Lokal mit `start.cmd -Konten -Account TestAdmin` eigenen Verwalter anlegen. Normales Konto über die vorgesehene Registrierung einrichten; mit normalem Konto laufen/springen/reiten, NPC, Händler, Bank, Fähigkeiten, Gruppe und Handel benutzen. Verwalterbefehle abweisen, keine falschen `Rule:`-Meldungen; Anmelden mit falschem Passwort/Fingerabdruck abweisen.
- [ ] N02: LAN bewusst starten, zweiter Rechner im eigenen Netz verbindet sich mit eigenem Passwort. Namensfehler, Bewegung, Chat, gemeinsames Spiel. Standardstart danach wieder lokal.
- [ ] N03: Internet/TLS erst mit ausdrücklich freigegebenem Testhost und zwei Netzen: Launcher Host/Join, Einladung, Ticket, falsche Fingerabdrücke, Client durch Tunnel, Neuverbindung nach Abbruch. Keine Passwörter oder Einladungsdaten ins Ticket/Log kopieren.
- [ ] N04: Frischer Klon auf einem anderen PC: Build, Selbsttest, installierten Client finden, anmelden, Figur erstellen und Welt betreten. Linux-Server mit echtem Client ist ebenfalls noch offen.

## Zwischenstand der Client-Prüfung (27.12.2026)

Vom Projektinhaber am echten Client beobachtet. Teilprüfungen sind bewusst nicht als vollständig bestandene Tests abgehakt. Ausgangsstand: `beb3185`.

| ID | Ergebnis | Beobachtung |
|---|---|---|
| H01 | Teilweise OK | Kauf, Silberabzug, eigener Inselname und Umbenennen funktionieren. Zweite Figur desselben Kontos erreicht dasselbe Haus. Auf der gesamten Baufläche fällt die Figur durch den Boden; gemeldete Position: Karte 4001, x -10342, y 30591, z 96472. |
| H02 | Teilweise OK | Die Gebäude-/Werkstattfenster öffnen sich; `!home resources` antwortet mit „Done“. Herstellung ist gesperrt. |
| H03, H04 | Nicht getestet, blockiert | Housing-Tutorial fehlt; Möbelplatzierung und Baupläne nach Freischaltung testen. |
| H05 | Teilweise getestet, blockiert | Herstellung meldet sinngemäß, dass Crafting noch nicht freigeschaltet ist. Anbau, Ausbau und Ernte noch offen. |
| H06, H07, H08 | Offen | Noch keine vollständige Prüfung. |
| K01 | Fehler in Teilprüfung | Nach Sprint, Sprung und Shift bleibt die Figur etwa eine Sekunde in der Luft stehen und fällt anschließend senkrecht zu Boden. Übrige Schritte offen. |
| K02 | Teilweise OK | Mit einem Fisch-Reittier ist Fliegen im Housing-Gebiet möglich; kein Boost und keine Boost-Animation. Fliegen funktioniert laut Nachtest auch auf Karte 2, Boost auch dort nicht. Panda kann in der Luft laufen; Sollverhalten sowie genaue Mount-ID und Boost-Fähigkeit noch feststellen. Fluganzeige für andere, Ausdauer und übrige Schritte offen. |
| K07 | Auffälligkeit, Sollverhalten prüfen | Der grüne Marker „Open World Respawn Point“ ist laut Tester bereits bei lebender Figur direkt in der Spielwelt auf jeder getesteten Karte sichtbar. Das Wiederbelebungsfenster selbst ist noch nicht geprüft. |
| W02 | Teilweise getestet | Auf der großen Weltkarte (M), außerhalb des Housing-Gebiets, sind annehmbare Quests nicht sichtbar; Filter und übrige Kartenfunktionen offen. |

Weitere Housing-Beobachtungen:
- Das Residence-Portal öffnet das Reisefenster und ermöglicht den Wechsel zwischen Inseln. Es bietet aber keinen Rückweg nach Cloudrise an.
- Der Residence Manager in Cloudrise öffnet die Inselkarte, ermöglicht aber keinen Teleport; Einreise über das Residence-Portal funktioniert laut Test.
- Strg+J zeigt die Aufforderung an, zuerst das Tutorial „Home in the Clouds“ abzuschließen, und bietet die Questannahme an. Nach „Confirm“ erscheint die Quest laut Tester nicht; im erneuten Test reproduziert. Ursache und genaue Serverantwort ungeprüft. Das könnte auch die Crafting-Sperre erklären.

Nachtest 27.12.2026 mit Export 64

- K01, Gleiten vom Projektinhaber bestätigt. „Home in the Clouds“ I bis III abgeschlossen. Die Reise vom Verwalter in Cloudrise auf Insel 1 gelang. Lou auf Karte 4001 öffnete danach die Kaufkarte ohne Reisefunktion. Beim Abholen der fehlenden Residence Quests protokollierte der Client einen Fehler.
- Export 67, 17:45–17:47. Das markierte Portal in Cloudrise führte auf Insel 1. Nach 392 und 586 gab es erneut einen Sturz. `!build` wurde vom Client wegen eines fehlenden Exports abgelehnt. Mit dem nächsten Build auf der Baufläche sowohl den Bauknopf als auch das korrigierte `!build` prüfen und einen Baum aus dem Lager platzieren. Die Anzeige unter „Residence Items“ dient der Vorschau.
- Weiter offen sind Strg+J mit drei Aufgaben, Anzeigen von Fortschritt und einmaliger Abholung, Rückportal am neuen Standort und H03–H05. Beim nächsten Sturz die Zeile `Housing: fall below planet …` im Serverprotokoll der Beobachtung zuordnen.
- Isolierter Client-Test mit `45c4d95`. H01 teilweise bestanden. Zufallskauf, Abzug von 200000 Silbereinheiten, Inselname und Reise von Lou zur eigenen Insel waren sichtbar. H03 blockiert. Die Figur stand am Ankunftspunkt und fiel beim ersten Schritt auf die sichtbare Baufläche durch. Das Protokoll erfasste den Sturz auf Insel 1 bei (-10503, 30163, 95981). Anschließend war die Kamera zwischen den Felsen.
- Nachtest mit der neuen Sturzrettung. Der Kauf überstand den Neustart. Der Sturz trat auch innerhalb von zwölf Sekunden nach Eintritt auf. Die Figur wurde am regulären Ankunftspunkt neu geladen. Automatisches Weiterlaufen mit G führte erneut in die Baufläche. Auf Landstufe 3 reproduziert. `!build` öffnete am Rand den Baumodus mit Raster. „Yellow Tree 4“ erschien in der Vorschau, beim Bestätigen wurde in diesem Versuch kein Paket 15 gesendet.

## Ergebnis melden

Für jeden Test entweder OK, Fehler, nicht getestet oder bekannte Lücke eintragen. Beispiel:

| ID | Ergebnis | Klasse/Karte | Was passiert ist |
|---|---|---|---|
| H01 | OK / Fehler / offen | | |
| H03 | OK / Fehler / offen | | |
| K02 | OK / Fehler / offen | | |

Bei Fehlern zusätzlich die reproduzierbaren Schritte und passenden kurzen Logausschnitte. Testergebnisse werden anschließend in [STAND.md](STAND.md) übernommen. Ein bestandener Selbsttest ist kein Ersatz für diese Prüfung.

## Nachtest mit Export 63

Export 62 war aktiv. Laut Spieltest blieben Sturz, fehlende Questannahme und fehlendes Gleiten bestehen. Das Rückportal steckte im Stein. Kein Punkt abgehakt.

- [ ] Mit berechtigtem Hausbesitzer zuerst die eigene Insel betreten. Im Questlog nach 4875 sehen, am Portal nach Cloudrise reisen. In der Mitte der Baufläche gehen und springen. Nach Shift sowohl Vorwärtsbewegung als auch Sinktempo und anschließenden normalen Sprung prüfen.

## Nachtest mit Export 62

- [ ] Auf angezeigter Stufe 37 oder höher Strg+J bestätigen. 4875 bei NPC 2005 und 4876 bei 13264 in Cloudrise abgeben. Für 4877 dort das Residence-Portal benutzen, zum Zentrum reisen und bei 11402 abgeben. Strg+J mit Haus sofort und nach Neuanmeldung prüfen. Ein vorhandenes Haus behalten.
- [ ] Verwalter in Cloudrise öffnet die Reise. Auf der Insel das zusätzliche Portal nach Cloudrise testen. Baufläche länger als 20 Sekunden begehen, dabei zwischen stabilem Boden und Rücksetzung an den Rand unterscheiden. Herstellung mit bekanntem Rezept prüfen.
- [ ] Auf Karte 5 mit neuer Figur vor Annahme der ersten Quest die beiden Karten prüfen. Nach Annahme soll das Angebot verschwinden.
- [ ] Auf Karte 2 mit Fisch 2528 hoch über freier Fläche nach vorn boosten. Im Log nach Skill 1000115 suchen. Zu Fuß nach Sprint, Sprung und Shift direkt bei der Landung erneut springen.

## Branches und nächste Schritte

`main` enthält Housing, Dungeons, Kampf, Gilden, Berufe, Kochen, den Kern der Ausrüstungsaufwertung sowie Freunde und Post. Die alten Nebenbranches für Freunde und Post wurden nach dem Vergleich ihrer Dateistände und lokaler Sicherung entfernt. Für den Spieltest mit Housing H01–H08 beginnen. Freunde und Post stehen unter S01 und S02.

Lokal gesichert sind die nicht abgeschlossene Edelstein-/Fassungsarbeit aus `.worktrees/aufwerten` (einschließlich neuer `server/Gems.cs`) und der unvollendete Merge aus `.worktrees/housing`. Die vier lokalen Housing-Codekorrekturen stimmen mit dem aktuellen GitHub-Stand überein; den Merge und die Arbeitskopien erst nach Sicherung/Prüfung aufräumen. Auch Arbeitskopien mit eigenem `data/` nie blind löschen. Der lokale PvP-Zweig hat noch keine eigenen Fortschritts-Commits. Die nächste Umsetzung nach den Client-Korrekturen richtet sich nach [PLAN.md](PLAN.md).
