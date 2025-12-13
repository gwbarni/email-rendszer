# email-rendszer
Email cím generáló, oszályozó és tároló program C# nyelven

## Feladata
A megadott név alapján automatikusan generál e-mail címet a megadott szolgáltatóhoz, emellett

-Figyeli a redundanciát

-Lehetőséget ad manuális változtatásra

-Automatikusan is képes ismétlődő email cím esetén kijavítani a problémát

## Fejlesztői környezet

### Visual Studio

VS Community 2022-es verziójában készült

C# nyelven, windows form grafikus környezetben készült, .NET framework felhasználásával

## Irányítás, Működtetés

A megfelelő szövegdobozba kell írni a felhasználó Vezeték- és Keresztnevét (vagy keresztneveit ha több van)

A Combo Box-ban lehet kiválasztani a szolgáltatót, amelyhez kívánunk email címet generálni

"Létrehozás" gomyb megnyomásával az alsó szövegdobozban megjelenik a generált cím

"Elfogad és Hozzáad"  megnyomásával a program megkíséreli az eddig létező címek listájához adni az újat, ha nem sikerül a "Manuális javítás" és "Automata javítás" gombok elérhetővé válnak

"Manuális javítás" megnyomásával lehatősége van a felhasználónak testreszabni a címet

"Mentés és Kilépés" gomb megnyomásakor a rendszer csoportosítva fájlba írja a létrehozot címeket és kilép. Ezeket a címeket következő indításkor beolvassa és listázza.
