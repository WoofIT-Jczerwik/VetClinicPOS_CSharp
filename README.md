Program VetClinicPOS to program, który ma pełnić funkcję POS (Point of Sale) dla kliniki weterynaryjnej. 
Klasy:
- Animal - klasa abstrakcyjna, po której dziedziczą inne "zwierzęce" klasy
- Dog - klasa dziedzicząca po Animal do obsługi psich pacjentów
- Cat - klasa dziedzicząca po Animal do obsługi kocich pacjentów
- Bird - klasa dziedzicząca po Animal do obsługi ptasich pacjentów
- PosSystem - klasa z obsługą logiki kasy fiskalnej

Program korzysta z klas, obiektów, metod, konstróktorów (np. : base w dziedziczeniu), a także właściwości { get; set; }.

Użyto enkapsulacji poprzez:

- Pola prywatne: np. private readonly List<(string, decimal)> _cart w klasie PosSystem. Dane te nie są dostępne z zewnątrz, można nimi zarządzać tylko przez publiczne metody AddService().

Dziedziczenie: Klasy Dog, Cat, Bird dziedziczą po Animal

Polimorfizm: zastosowany poprzez nadpisywanie metod w klasie dziedziczącej z użyciem słowa kluczowego override, np. metody DisplayInfo().

Abstrakcja: klasa Animal jest zdefiniowana jako abstracyjna i nie możemy zainicjalizować jej instancji.

Program działa (uruchomiony w Visual Studio), a AI było używane tylko aby pomóc wykryć błędy w napisanym kodzie (skorygować błędne metody, poprawić użycie pritate/public etc.)
