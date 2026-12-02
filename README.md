# Hariak programatzea C#-n

Ireki `Hariak.csproj` Windowsen Visual Studiorekin (.NET mahaigaineko
garapena eta .NET 8 SDK) eta sakatu F5. Terminaletik, proiektuaren
karpetan, `dotnet run` ere erabil daiteke. Menuak 1etik 7ra bitarteko
ariketak irekitzen ditu. Irteerak eta interfazea euskaraz daude.

| Ariketa | Zer probatu |
| --- | --- |
| 1. Hari sinplea | Mezu nagusiaren aurreko `Join()` deiarekin, hariaren agurra beti lehenago agertzen da. Dei hori gabe, bi mezuen ordena planifikatzailearen araberakoa da. |
| 2. 30 hari | Hari bakoitzak bere indizea jasotzen du. Nagusiaren mezua hariak abiatzeko begiztaren ostean idazten da. 30 agurren ordena aldakorra da. |
| 3. Webguneak | Lau hari abiatzen dira eta nagusiak lauei `Join()` egiten die. `WebEmaitzak` karpetan, izenburutik eratorritako `.txt` bakoitzean, titulua eta `a` etiketetako HTTP/HTTPS esteka absolutuak daude. Interneteko konexioa behar da. URL bat huts egiten badu, errorea kontsolan ikusiko da. |
| 4. Race condition | Bi hariek 1.000 aldiz handitzen dute kontagailua. Babesik gabe irakurketa eta idazketak txandakatzen dira eta emaitza 1.000 da. `lock` erabilita, handitze osoa babestuta dago eta emaitza 2.000 da. |
| 5. Deadlock | A eta B alderantziz hartzean, hari bakoitza bestearen zain geratzen da. Main-ek itxaronaldi mugatua du eta blokeatutako atzeko hariekin ere programa itxi daiteke. Bertsio zuzenduan bi hariek A eta gero B hartzen dituzte. |
| 6. Mahaigaineko kontaketa | Saiatu agurtzen edo testuko letra lodia aldatzen 10etik 0rako kontaketa egiten ari den bitartean. UI harian eginda sarrerak zain geratzen dira. Atzeko hariarekin, leihoak erantzuten jarraitzen du eta `Progress<T>` bidez erakusten ditu zenbakiak. |
| 7. Gamelu lasterketa | Aukeratu 2–5 gamelu (3 lehenetsita) eta sakatu **Hasi**. Gamelu bakoitza ausazko tarteetan aurreratzen da. Lehenengoa 100era iristean, gainerakoak gelditzen dira eta berriro hasi daiteke. |

## 7. ariketako galdera

Ordenagailu berean jokalariek galderak txandaka edo leiho berean
erantzuten badituzte, UIaren gertaerek nahikoa dute. Erantzun zuzena
jasotzean dagokion gameluaren barra eguneratzen da. Aldi bereko sareko
jokalariak edo baliozkotze motelak gehituz gero, eragiketa asinkronoak
erabil daitezke leihoak erantzuten jarrai dezan. Puntuazioa eta irabazlea
leku bakarrean eguneratzeak aldibereko gatazkak saihesten ditu.

## Oharrak

Webgunea aztertzeko funtzioa eta gameluen simulazioa IAren laguntzarekin
prestatu dira. Web azterketak deskargatutako HTMLa erabiltzen du.
Gamelu bakoitzaren `Task.Delay`-k beste gameluei eta leihoari jarduten uzten die.
