# 🚀 Infinity Clicker (WPF)

Prosta, niezwykle wciągająca gra typu **clicker** stworzona w technologii **WPF (C#)**. Głównym celem gracza jest klikanie, kupowanie ulepszeń i strategiczne zarządzanie punktami, aby osiągnąć ostateczny cel: **przekroczenie limitu pamięci typu `double` i osiągnięcie matematycznej nieskończoności!**

## ✨ Funkcje gry

* **Dynamiczny klikacz:** Każde podstawowe kliknięcie zwiększa licznik o bazową wartość powiększoną o zakupione bonusy.
* **System ulepszeń:** Możliwość kupowania stałych bonusów do każdego kliknięcia (+5, +10, +50) o rosnącym koszcie.
* **Przycisk Potęgowania:** Zaawansowane ulepszenie, które potęguje Twoje aktualne punkty, pozwalając na błyskawiczny wzrost.
* **Inteligentny interfejs:** Przyciski ulepszeń automatycznie aktywują się i dezaktywują w zależności od posiadanych funduszy.
* **Warunek wygranej:** Gra kończy się specjalnym komunikatem w momencie osiągnięcia wartości `double.IsPositiveInfinity`.

## 🎮 Mechanika i Cennik

| Ulepszenie | Koszt początkowy | Skalowanie kosztu | Efekt |
| :--- | :--- | :--- | :--- |
| **Dodaj 5** | 10 pkt | `Koszt * 1.5` | Zwiększa moc kliknięcia o **+5** |
| **Dodaj 10** | 50 pkt | `Koszt * 1.6` | Zwiększa moc kliknięcia o **+10** |
| **Dodaj 50** | 200 pkt | `Koszt * 1.7` | Zwiększa moc kliknięcia o **+50** |
| **Potęguj** | 1 000 pkt | `Koszt * 3.0` | **Podnosi aktualne punkty do kwadratu!** |

## 🛠️ Wymagania i Uruchomienie

1. **Środowisko:** .NET Core 3.1 / .NET 5.0+ lub .NET Framework (w zależności od konfiguracji projektu WPF).
2. **IDE:** Visual Studio 2019 / 2022 lub JetBrains Rider.

### Instrukcja uruchomienia:
1. Sklonuj repozytorium:
   ```bash
   git clone https://github.com
   ```
2. Otwórz plik rozwiązania `.sln` w swoim IDE.
3. Skompiluj i uruchom projekt za pomocą przycisku **Start / Run**.

## 📝 Kod źródłowy (Logika)

Główna logika gry opiera się na prostym zarządzaniu stanem zmiennych typu `double` oraz dynamicznym formatowaniu waluty przy użyciu metody `ToString("N0")` dla zapewnienia czytelności dużych liczb. Przekroczenie limitu liczbowego wywołuje metodę `CheckWinCondition()`, która resetuje grę do ustawień początkowych po wygranej.
