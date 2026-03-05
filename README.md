# UniDesk

> **Opis:** Projekt bazowy aplikacji ASP.NET Core MVC stworzony w ramach laboratoriów.
1. Program.cs: Serce i punkt wejścia. Tutaj konfigurujemy serwer (Kestrel), wstrzykiwanie zależności (DI) i potok żądań (Middleware).
2. Controllers (Kontrolery): "Mózg" operacji. Przyjmują żądanie z przeglądarki, zbierają dane i decydują, który widok zwrócić. Klasa musi dziedziczyć po Controller.
3. Views (Widoki): Zwracany HTML. Pliki .cshtml używają silnika Razor (mix HTML i C#). Złota zasada: zero logiki biznesowej w widokach.
4. wwwroot: Jedyny folder publicznie dostępny z zewnątrz. Tu trzymamy pliki statyczne (CSS, JS, obrazki).

---

## Jak uruchomić projekt w Visual Studio

Jeżeli korzystasz z Visual Studio i nie chesz się bawić z terminalem, to wykonaj poniższe kroki:

1. Przejdź do głównego folderu repozytorium.
2. Otwórz plik rozwiązania, klikając dwukrotnie: `UniDesk.sln`.
3. Po załadowaniu projektu w Visual Studio, wciśnij klawisz `F5` (lub kliknij zieloną strzałkę "Start" na górnym pasku narzędzi).
4. Visual Studio automatycznie skompiluje projekt i uruchomi domyślną przeglądarkę.
5. Na stronie głównej powinien przywitać Cię napis: **Hello UniDesk** (przynajmniej na razie).

---

## Jak uruchomić projekt z poziomu Terminala (CLI)

Jeśli wolisz jednak pracować z wierszem poleceń, postępuj zgodnie z poniższymi krokami. 

Upewnij się, że znajdujesz się w głównym katalogu repozytorium (tam, gdzie leży plik `UniDesk.sln`).


```bash
dotnet build
```

Następnie odpalamy poniższą komendę 

```bash
dotnet run --project src/UniDesk.Web/UniDesk.Web.csproj
```

Po poprawnej komplikacji, w konsoli powinien pojawić się komunikat z adresem lokalnym, np.:
```bash
Now listening on: http://localhost:xxxx
```
Skopiuj ten adres, wklej w przeglądarkę i ciesz się działającą stroną.

Aby zatrzymać działanie serwera w terminalu, użyj skrótu Ctrl + C.


