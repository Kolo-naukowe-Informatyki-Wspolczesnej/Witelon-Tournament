# Witelona Tournament

Edukacyjna gra logiczno-programistyczna 2D stworzona w silniku **Unity**, przygotowana jako projekt Koła Naukowego Informatyki Współczesnej dla **Collegium Witelona**. Rozgrywka polega na zaplanowaniu sekwencji ruchów postaci w celu dotarcia do mety przy wykorzystaniu jak najmniejszej liczby kroków oraz w jak najkrótszym czasie.

---

## Mechanika gry

* **Programowanie kolejki ruchów:** Gracz układa sekwencję komend kierunku (`Góra`, `Dół`, `Lewo`, `Prawo`), a następnie uruchamia ich wykonanie przyciskiem **Start**.
* **Ruch ślizgowy (siatka 2D):** Po otrzymaniu komendy kierunku postać porusza się w linii prostej aż do napotkania przeszkody lub osiągnięcia mety.
* **Elementy interaktywne na planszy:**
  * **Przyciski i bramki:** Najechanie na przycisk odblokowuje powiązaną z nim bramkę.
  * **Portale:** Teleportują punkt ruchu gracza pomiędzy połączonymi parami portali z zabezpieczeniem przed zapętleniem (cooldown).
* **System punktacji i sesji:** Gra rejestruje nazwę szkoły/gracza, mierzy czas przejścia poziomu, zlicza wykonane kroki i zapisuje końcowy wynik do pliku lokalnego

---

## Sterowanie

| Klawisz / Akcja | Funkcja |
| :--- | :--- |
| **Interfejs UI (Strzałki / Start)** | Dodawanie komend do kolejki i uruchomienie sekwencji |
| **ESC** | Pauza / Wznowienie gry |
| **R** *(w menu pauzy)* | Pełny reset aktualnego poziomu i timera |
| **M** *(w menu pauzy)* | Powrót do menu głównego |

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



---

## Planowane ulepszenia

* Podmiana grafik tymczasowych (placeholderów) na docelową oprawę wizualną 2D.


* Skalowanie interfejsu UI (`CanvasScaler` -> *Scale With Screen Size*) pod różne rozdzielczości ekranów.


## Autorzy
* Miron Kwiatkowski: [https://github.com/miron-kwiatkowski](https://github.com/miron-kwiatkowski)
* Julia Kozłowska: [https://github.com/1JuliaKozlowska](https://github.com/1JuliaKozlowska)
* Mateusz Bogacz-Drewniak: [https://github.com/mateusz-bogacz-collegiumwitelona/](https://github.com/mateusz-bogacz-collegiumwitelona/)