# Dokumentacja gry Casterly Castle

Mateusz Górski, Wojciech Fortuna

## 1. Opis gry

W ramach projektu przygotowaliśmy grę o tytule „Casterly Castle”, co można tłumaczyć jako „Zamkowy Zamek”. Sama gra zalicza się do kategorii gier typu base defence (obrona bazy). Gra polega na obronie średniowiecznego zamku przed hordami nieumarłych zombie, a my wcielamy się w rycerza, który ma bronić zamku i znajdującego się w nim skarbu. W swoim arsenale ma niezawodny miecz oraz umiejętność rzucania kul ognia. Gra nie miała bezpośrednich inspiracji. Chcieliśmy stworzyć grę, która będzie polegała na obronie wybranego punktu.

## 2. Użyte narzędzia

Do stworzenia naszej gry użyliśmy silnika Unity w wersji 6.3, a wszystkie skrypty zostały napisane w języku C#.

## 3. Opis mechaniki gry

Świat gry został przedstawiony w formie 3D i składa się z zamku oraz terenu wokół niego. Sam zamek składa się z murów, których przeciwnicy nie mogą zniszczyć, ale także z bramy, która może ulec zniszczeniu. Dodatkowo możemy ją otwierać i zamykać. Wewnątrz zamku znajduje się studnia ze złotem, której musimy bronić. Dookoła zamku znajdują się artefakty w postaci drzew, których pozycja jest generowana losowo.

W grze używamy kamery pierwszoosobowej, a więc to, co widzimy na ekranie, odpowiada mniej więcej widokowi z hełmu rycerza.

Naszą postacią jest wspomniany wcześniej rycerz. Może on poruszać się w każdym kierunku oraz skakać przy pomocy klawiszy klawiatury, natomiast rozglądanie odbywa się przy użyciu myszy. Posiada on 100 jednostek zdrowia, które traci, kiedy zostanie trafiony przez przeciwników. Sami przeciwnicy pojawiają się w odgórnie wyznaczonym polu do momentu spełnienia warunku dotyczącego całkowitej liczby przeciwników. Każdy z nich posiada 100 punktów zdrowia i próbuje dotrzeć oraz zaatakować bramę zamku, studnię ze złotem lub gracza, w zależności od tego, który cel znajduje się najbliżej.

Walka polega na atakach mieczem lub wystrzeliwaniu kul ognia w celu zadawania obrażeń przeciwnikom. Możemy również unikać ataków przeciwników poprzez odpowiednio szybkie opuszczanie ich zasięgu ataku.

## 4. Assety

W naszym projekcie używaliśmy darmowych assetów, które pobieraliśmy z serwisów https://assetstore.unity.com/ oraz https://www.mixamo.com/#/.

## 5. Użycie AI

W samej grze używaliśmy AI do generowania grafik. Do poruszania się przeciwników i znajdowania ścieżek wykorzystaliśmy podejście oparte na agentach, a ich zachowanie zostało zaimplementowane przy użyciu maszyn stanów.

## 6. Uruchomienie gry

W celu uruchomienia gry należy załadować projekt do edytora Unity i go zbudować, ponieważ gotowa wersja gry okazała się zbyt duża zarówno na GitHuba, jak i platformę UPEL. Mimo tego załączamy link do Google Drive. Dopóki będzie on aktywny, można z niego pobrać gotową do uruchomienia wersję gry:

https://drive.google.com/drive/folders/1_6Rvltn4m3dOneSNTmJL30CcHkoD6hig?usp=sharing

## 7. Zrzuty ekranu

W tym miejscu należy umieścić zrzuty ekranu przedstawiające rozgrywkę oraz najważniejsze elementy gry.

![Zrzut ekranu 1](./img/scr1.png)

![Zrzut ekranu 2](./img/scr2.png)
