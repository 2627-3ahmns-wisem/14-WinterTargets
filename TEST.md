## Testfälle

# Test 1 – Punktevergabe
**Durchführung:** Verschiedene Targets wurden getroffen
**Erwartet:** Der Score erhöht sich entsprechend der Punktewerte
**Tatsächlich:** Funktioniert genauso wie erwartet Die Punkte werden korrekt hinzugefügt

# Test 2 – Spawn Verteilung
**Durchführung:** Spiel gestartet und mehrere Targets beobachtet
**Erwartet:** Targets erscheinen an zufälligen Positionen. Target 0 das Geschenk erscheint am häufigsten, Target 2 die Schneeflocke am seltensten und Target 1 öfter als 2 aber seltener als 0
**Tatsächlich:** Die Spawn Verteilung funktioniert wie vorgesehen

# Test 3 – Target Bewegung
**Durchführung:** Targets während des Spiels beobachtet
**Erwartet:** Targets bewegen sich und wechseln an den Spielfeldgrenzen ihre Richtung
**Tatsächlich:** Bewegung und Richtungswechsel funktionieren gut

# Test 4 – Countdown
**Durchführung:** Spiel bis zum Ablauf der Zeit laufen lassen.
**Erwartet:** Countdown zählt bis 0 herunter. Danach erscheint der Win Screen und das Spawnen wird gestoppt
**Tatsächlich:** Funktioniert wie erwartet

# Test 5  Neustart
**Durchführung:** Nach Ablauf der Zeit den "Restart" Knopf gedrückt
**Erwartet:** Score wird zurückgesetzt, Countdown startet erneut bei 60 Sekunden und der Win Screen verschwindet (Highscore wird gespeichert)
**Tatsächlich:** Neustart funktioniert korrekt Highscore wird gespeichert

# Test 6 – Grenzfall: Treffer nach Zeitablauf
**Durchführung:** Versucht, unmittelbar nach Ablauf des Countdowns ein Target zu treffen
**Erwartet:** Der Score darf sich nach Spielende nicht mehr erhöhen
**Tatsächlich:** Der Score bleibt unverändert

# Fehler und Fehlerbehebung

Bei den durchgeführten Testfällen wurde kein Fehler gefunden. Es war daher keine Fehlerbehebung notwendig.