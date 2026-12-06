# Checklista för namnbyte

## Beslutat namn

Programmet läser musikdata ur PSARC- och Feedpak-arkiv och exporterar bland
annat tabulatur, MIDI, LRC och heatmap. PSARC i namnet ger en tydlig koppling
till den ursprungliga huvudfunktionen, men beskriver inte längre alla
inmatningsformat.

- **Produktnamn:** PsarcKit
- **CLI-kommando:** `psarckit`
- **GitHub-repo:** `nma76/psarckit` (bytt efter v3.0.0 enligt användarens
  senare beslut; det ursprungliga beslutet var att behålla den gamla sluggen
  tills vidare).
- Namnet behåller kopplingen till PSARC och signalerar ett verktyg med flera
  funktioner. Det är kort och lätt att skriva. Programmet stöder även Feedpak;
  dokumentationen ska fortsätta ange formatstödet tydligt.

Kontrollera innan beslut att namnet inte krockar med befintliga projekt,
domännamn eller paket. Välj ett stabilt produktnamn och ett CLI-kommando som
är enkelt att skriva; de behöver inte nödvändigtvis vara identiska.

## Föreslagen ordning

- [x] 1. Besluta namn- och övergångspolicy: Produktnamnet är **PsarcKit**,
  CLI-kommandot `psarckit`. Vid namnbytesplaneringen valde användaren att
  tillfälligt behålla `nma76/psarc2tab`; efter v3.0.0 beslutade användaren att
  byta repo till `nma76/psarckit`.
  Användaren har beslutat att ingen bakåtkompatibilitet behövs: gamla CLI-
  kommandon, filer, assemblies, namespaces, package-ID:n och miljövariabler
  ska bytas och får inte behållas som alias. Byt `PSARC2TAB_VGMSTREAM` till
  `PSARCKIT_VGMSTREAM`. Målversionen för namnbytet är `v3.0`; låt befintliga
  tags och releases ligga kvar och uppdatera changelog före den nya taggen.
- [x] 2. Inventera alla gamla namn och identifierare: `rg -n -i 'psarc2tab|Psarc2Tab'`
  inklusive källkod, projektfiler, tester, dokumentation och byggskript. Baslinjen
  gav 319 träffar i 16 produktnamnade projektfiler/lösningsfiler samt källkod,
  tester, README, AGENTS, historisk TODO/changelog, SVG-förhandsvisningar och
  GitHub Actions. Bland konkreta tekniska identifierare finns namespace/using,
  projektvägar, apphost (`Psarc2Tab.Cli`), testernas temporärfilprefix,
  `PSARC2TAB_VGMSTREAM`, paket/artifact-prefixet `psarc2tab-` och GitHub-slugen
  `nma76/psarc2tab`. Historiska ändringsposter och själva migreringschecklistan
  behåller gamla namnet som historisk källa; aktiva produktinstruktioner byts.
- [x] 3. Efter v3.0.0 bad användaren att byta den aktuella `origin`-adressen
  till `git@github.com:nma76/psarckit.git` och uppdatera README-badges/länkar.
  Den lokala remote-inställningen gäller alla grenar i checkouten.
- [x] 4. Byt solution-, projekt- och testprojektens namn samt fil-/katalognamn.
  Uppdatera alla project references, solution-poster och CI-sökvägar.
- [x] 5. Byt kodens namespace, typer och interna produktidentifierare. Se över
  assembly names, root namespace, package ID och eventuella metadata-ID:n.
- [x] 6. Byt det faktiska CLI-kommandot/binärnamnet för alla publicerade
  plattformar. Kontrollera executable name, apphost, publish-artifacts,
  self-contained paket och eventuella paket-/installationsskript. Alla fyra
  release-RID:er publicerades lokalt under `/tmp` med apphost `psarckit` eller
  `psarckit.exe`; linux-arm64 kördes och visade version/hjälp. Övriga exekverbara
  filer kunde inte köras på värdplattformen och inväntar CI-smoke-test.
- [x] 7. Uppdatera CLI-hjälp, versionsutskrift, felmeddelanden, miljövariabler
  (nu `PSARCKIT_VGMSTREAM`), README, dokumentation och exempel.
- [x] 8. Uppdatera GitHub Actions, release-workflow, namn på byggartefakter,
  release-texter, checksumfiler, badges och README-länkar.
- [x] 9. Bestäm releasehanteringen: låt gamla taggar och releaser ligga kvar;
  använd `v3.0.0` och den nya namngivningen framåt. Användaren har beslutat att
  gamla kommandon och identifierare inte ska ha alias eller wrapper.
- [x] 10. Uppdatera installationsanvisningar för varje operativsystem, paketering,
  automatisering, exempelskript och eventuella namn på användarinställningar/sökvägar.
- [x] 11. Kontrollera licens- och upphovsrättstexter, tredjepartsmeddelanden,
  interna dokumentationslänkar och projektbeskrivningen på GitHub. Inga
  produktägda licens-/NOTICE-filer behövde namnändras, upstream-notiser är
  oförändrade, och användaren har bekräftat att GitHub About-informationen är
  korrekt samt att inga GitHub-funktioner verkar trasiga.
- [x] 12. Slutlig sökning med `git grep -n -i -E
  'psarc2tab|Psarc2Tab|PSARC2TAB'` genom spårade filer. Inga oavsiktliga
  produktidentifierare återstår i källkod, tester, konfiguration eller
  workflows. Kvarvarande träffar är avsiktliga: README:s uppgraderingsavsnitt
  nämner gamla namn för migrering, och TODO/changelog/denna checklista innehåller
  historik och policy. Den nya repo-sluggen är `nma76/psarckit`.
  Genererade `bin/obj`-filer har rensats före sökningen och återskapats efteråt.
- [x] 13. Release-build och tester passerade lokalt; användaren bekräftade
  Debug-/Release-byggen, `dotnet test` och CI. Native publicerings-smoke-tester
  passerade för alla fyra RID:ar. Changelog uppdaterades, namnbytesgrenen
  mergades till `develop` och GitHub Release `v3.0.0` publicerades med alla
  fyra plattformspaket och SHA-256-checksummor.

## Att tänka på

- Gamla Git-taggar, releaser och nedladdningslänkar kan finnas i externa
  anvisningar; ändra eller flytta dem inte utan att kontrollera följderna.
- GitHubs omdirigering hjälper för repo och Git-remotes, men kontrollera även
  workflow-token, hemligheter, webhooks och tredjepartstjänster.
- Om binärnamnet ändras kan användarnas skript och PATH-installationer sluta
  fungera. Bestäm om det gamla kommandot ska finnas kvar som alias en tid.
- Namnbytet ändrar inte formatstödet. PSARC, Rocksmith och Feedpak ska fortsatt
  beskrivas som format eller ekosystem, oavsett produktnamn.
