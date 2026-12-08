# Witelon Tournament

Edukacyjna gra logiczno-programistyczna 2D stworzona w silniku **Unity**, przygotowana jako projekt **Koła Naukowego Informatyki Współczesnej** dla **Collegium Witelona**. Rozgrywka polega na zaplanowaniu sekwencji ruchów postaci w celu dotarcia do mety przy wykorzystaniu jak najmniejszej liczby kroków oraz w jak najkrótszym czasie.

> **Pełna dokumentacja projektu (zasady turnieju, instrukcja stanowiskowa, architektura kodu oraz opis mechanik) dostępna jest w [Wiki repozytorium](https://github.com/Kolo-naukowe-Informatyki-Wspolczesnej/Witelon-Tournament/wiki).**

> **Pobierz gotową grę (Windows):** Najnowszą spakowaną wersję gotową do uruchomienia bez instalacji Unity znajdziesz w sekcji **[Releases (Pobierz najnowszą wersję)](https://github.com/Kolo-naukowe-Informatyki-Wspolczesnej/Witelon-Tournament/releases/latest)**.
---

## Mechanika gry

* **Interaktywna instrukcja (Jak Grać):** Dostępny z poziomu menu głównego panel pomocy z opisem zasad oraz krótkimi materiałami wideo demonstrującymi działanie elementów na planszy.
* **Programowanie kolejki ruchów:** Gracz układa sekwencję maksymalnie 15 komend kierunku (`Góra`, `Dół`, `Lewo`, `Prawo`), a następnie uruchamia ich wykonanie przyciskiem **Start**.
* **Ruch ślizgowy (siatka 2D):** Po otrzymaniu komendy kierunku postać porusza się w linii prostej aż do napotkania przeszkody lub osiągnięcia mety.
* **Elementy interaktywne na planszy:**
  * **Przyciski i bramki:** Najechanie na przycisk przełącza stan powiązanej z nim bramki (otwiera lub zamyka przejście).
  * **Portale:** Teleportują punkt ruchu gracza pomiędzy połączonymi parami portali z zabezpieczeniem przed zapętleniem (cooldown).
* **System punktacji i sesji:** Gra rejestruje nazwę szkoły, mierzy czas przejścia poziomu, zlicza wykonane kroki i zapisuje końcowy wynik do pliku lokalnego.

---

## Sterowanie

| Klawisz / Akcja | Funkcja |
| :--- | :--- |
| **Interfejs UI (Strzałki / Start)** | Dodawanie komend do kolejki i uruchomienie sekwencji |
| **ESC** | Pauza / Wznowienie gry |
| **R** *(w menu pauzy)* | Pełny reset aktualnego poziomu i timera |
| **M** *(w menu pauzy)* | Powrót do menu głównego |

---

## Zapis wyników (`wynik.csv`)

Po ukończeniu rozgrywki dane są dopisywane do pliku `wynik.csv` w następującym formacie:

```csv
Nazwa szkoły;Czas;Ilość kroków;Wynik;Data

```

Domyślna lokalizacja pliku na systemie Windows:
`%userprofile%\AppData\LocalLow\<NazwaFirmy>\<NazwaProjektu>\wynik.csv`

---

## Wymagania i uruchomienie

1. **Silnik:** Unity `2022.3.62f3`
2. **Pakiety:** `TextMeshPro`, `2D Tilemap Editor`
3. Sklonuj repozytorium i otwórz folder projektu przez **Unity Hub**.
4. Upewnij się, że scena menu głównego znajduje się pod indeksem `0` w **Build Settings** (wymagane przez `MenuController.ExitToMenu()`).

Szczegółową konfigurację warstw, tagów oraz ustawień scen znajdziesz w sekcji **[Konfiguracja środowiska](https://github.com/Kolo-naukowe-Informatyki-Wspolczesnej/Witelon-Tournament/wiki/Config)** na Wiki.

---

## Planowane ulepszenia

* Podmiana grafik tymczasowych (placeholderów) na docelową oprawę wizualną 2D.
* Skalowanie interfejsu UI (`CanvasScaler` -> *Scale With Screen Size*) oraz kamery pod różne rozdzielczości ekranów.
* Przygotowanie skryptu automatycznie scalającego pliki `wynik.csv` ze wszystkich stanowisk konkursowych w jeden zbiorczy ranking.

---

## Autorzy

* **Miron Kwiatkowski** – [GitHub](https://github.com/miron-kwiatkowski)
* **Julia Kozłowska** – [GitHub](https://github.com/1JuliaKozlowska)
* **Mateusz Bogacz-Drewniak** – [GitHub](https://github.com/mateusz-bogacz-collegiumwitelona/)
* **Nadia Duplaga** – [GitHub](https://github.com/NadiaDuplaga)
