Projekt podzieliłem na modele, serwis oraz kod demonstracji w program.cs.
modele przechowują tylko stany i opisy obiektów. Serwis zawiera całą logike aplikacji. interfejs tylko wyświetla wyniki.

Program stosuje zasade kohezji ponieważ, każda klasa ma swoje konkretne określone zadanie, np klasa rentalService która zajmuje się logiką aplikacji

Program ma niskie sprzężenie ponieważ klasy są od siebie niezależne. Zmiena np przechowywania użytkowników, nie wpłynie na klase sprzętu

Mam dwie klasy abstrakcyjne, by nie powtarzać tych samych częsci kodu bez sensu, logike w serwisie by wszystkie metody logiki były w jednym miejscu. No i mam foldery dla czytelniejszego przechowywania