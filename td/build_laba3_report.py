from pathlib import Path
import re
import shutil
import json
import zipfile

ROOT = Path(__file__).resolve().parent
SOURCE = Path(r'C:\Users\gitfo\Downloads\Telegram Desktop')
SOURCE_FILES = {f'R{i}': SOURCE / f'R{i} (3).txt' for i in range(1, 6)}
target = ROOT / 'Laba3.tex'
backup = ROOT / 'Laba3_przed_wynikami.bak'
if not backup.exists():
    shutil.copyfile(target, backup)
original = backup.read_text(encoding='utf-8')
logs = {router: path.read_text(encoding='utf-8-sig').splitlines()
        for router, path in SOURCE_FILES.items()}
evidence = []


def block(router, line):
    lines = logs[router]
    assert lines[line - 1].startswith(router + '#'), (router, line)
    end = line
    while end < len(lines) and not re.match(r'^R\d(?:\([^)]*\))?#', lines[end]):
        end += 1
    selected = lines[line - 1:end]
    while selected and not selected[-1].strip():
        selected.pop()
    assert selected
    evidence.append({'router': router, 'original_file': SOURCE_FILES[router].name,
                     'line_start': line, 'line_end': line + len(selected) - 1,
                     'command': selected[0].split('#', 1)[1]})
    return '\n'.join(selected)


def listing(router, line, heading=True):
    text = block(router, line)
    cmd = text.splitlines()[0].split('#', 1)[1]
    short_heading = {
        'show ip ospf interface | include protocol|Cost': 'Koszty interfejsów OSPF',
        'show interface | include protocol|BW': 'Przepustowość interfejsów',
    }.get(cmd, cmd)
    heading_text = rf'\subsubsection*{{{router} -- {short_heading}}}' + '\n' if heading else ''
    return (heading_text + f'% Źródło: {router}.txt, od wiersza {line}.\n'
            + '\\begin{lstlisting}[basicstyle=\\ttfamily\\scriptsize]\n'
            + text + '\n\\end{lstlisting}\n\n')


def excerpt(router, start, end, command, stage):
    selected = logs[router][start - 1:end]
    evidence.append({'router': router, 'original_file': SOURCE_FILES[router].name,
                     'line_start': start, 'line_end': end, 'command': command,
                     'fragment': True, 'stage': stage})
    return (f'% Źródło: {router}.txt, wiersze {start}--{end}; etap {stage}.\n'
            + '\\begin{lstlisting}[basicstyle=\\ttfamily\\scriptsize]\n'
            + '\n'.join(selected) + '\n\\end{lstlisting}\n\n')


# Retain the title and the existing addressing and configuration description.
body_start = original.index('\\section{Podstawowa konfiguracja urządzenia}')
sec2_start = original.index('\\section{Wstępna konfiguracja protokołu OSPF}')
prefix = original[:body_start]
# Console-session banners and the host login records date the lab to 2 December.
# Preserve the title layout while correcting its transposed day and month.
prefix = prefix.replace(r'{\large 12.02.2026 \par}', r'{\large 02.12.2026 \par}', 1)
prefix = prefix.replace(r'\begin{titlepage}', r'\hypersetup{pageanchor=false}'+'\n'+r'\begin{titlepage}', 1)
prefix = prefix.replace(r'\end{titlepage}', r'\end{titlepage}'+'\n'+r'\hypersetup{pageanchor=true}', 1)
sec1 = original[body_start:sec2_start]
sec1 = sec1[:sec1.index('% ==========================================\n% KOLEJNE CZĘŚCI')]
sec1 = sec1.replace('Rezerwacja adresów loopback', 'Plan adresacji interfejsów loopback')
sec1 = sec1.replace('Planowany adres', 'Adres IP')
sec1 = sec1.replace('Na potrzeby kolejnego etapu zaplanowano adresy',
                    'Na potrzeby etapu 3.2 przyjęto adresy')
sec1 = sec1.replace('Celem części 3.1 jest przygotowanie adresacji IPv4, konfiguracja',
                    'Celem pierwszego etapu było przygotowanie adresacji IPv4, konfiguracja')
old_note = sec1[sec1.index('\\textbf{Podstawa opracowania.}'):sec1.index('\\subsection*{Konfiguracja interfejsów fizycznych}')]
new_note = r'''\textbf{Podstawa opracowania.} Raport opracowano na podstawie
instrukcji i pięciu zapisów konsoli: \texttt{R1.txt}--\texttt{R5.txt}.
Wydruki w raporcie pochodzą z tych plików. Powtarzające się odczyty
pominięto, a wybrane wyniki zachowano bez poprawiania adresów,
metryk, wieku lub numerów sekwencyjnych LSA. Braki w rejestracji
oraz wykorzystanie późniejszego pomiaru oznaczono w treści.

'''
sec1 = sec1.replace(old_note, new_note)
sec1 = sec1.replace('Poniższe zestawy poleceń realizują plan',
                    'Poniższe zestawy przedstawiają konfigurację zgodną z planem')
sec1 = sec1.replace('Przed uruchomieniem OSPF na każdym routerze należy zebrać pełny\nwynik polecenia',
                    'Przed uruchomieniem OSPF na każdym routerze zebrano pełny\nwynik polecenia')
sec1 = sec1.replace('Są to polecenia do wykonania, a nie zapis\nuzyskanych odpowiedzi:',
                    'Są to przykłady dodatkowej kontroli adresacji; w zapisach części 3.1\nnie utrwalono wyników tych prób:')
old_cdp_note = r'''CDP nie potwierdza zgodności adresów i masek IPv4. Sąsiad może
być widoczny mimo błędnej konfiguracji IP. Dlatego wyniki należy
porównać z \texttt{show ip interface brief}, a adresację sprawdzić
dodatkowo próbą \texttt{ping} do drugiego końca każdego łącza.'''
new_cdp_note = r'''CDP potwierdza wykrycie bezpośrednio połączonych sąsiadów,
ale nie poprawność adresów i masek IPv4. Adresy i maski interfejsów
zestawiono w planie adresowania; ich konfigurację dokumentują
dołączone zapisy konsoli, w tym końcowe wyniki
\texttt{show running-config}. Wyniki prób \texttt{ping} z R4 do R1
przedstawiono w części 3.5.'''
assert old_cdp_note in sec1
sec1 = sec1.replace(old_cdp_note, new_cdp_note, 1)
old_verification = r'''\textit{Miejsce na rzeczywiste wyniki weryfikacji R1--R5:
wydruki CDP, stan interfejsów i opis ewentualnych rozbieżności.
Brak zapisów konsoli w dostarczonych materiałach.}'''
new_verification = r'''\subsubsection*{Zarejestrowane sąsiedztwa}
Wyniki wszystkich pięciu routerów potwierdzają porty i sąsiadów
z tabeli~\ref{tab:cdp}. R1 ma jednego sąsiada, R2--R4 po trzech,
a R5 dwóch. Sąsiedztwa odpowiadają topologii z instrukcji.

'''
for router, line in [('R1', 105), ('R2', 107), ('R3', 104), ('R4', 164), ('R5', 100)]:
    new_verification += listing(router, line)
new_verification += r'''W początkowej konfiguracji R4 omyłkowo użyto adresów przeznaczonych
dla R3. W tym samym zapisie skorygowano adresy, usunięto adres
z nieużywanego Ethernet0/0 i wyłączono ten port. Poniższy odczyt
potwierdza już poprawne adresy i stan \texttt{up/up} trzech łączy R4.

'''
new_verification += listing('R4', 153)
sec1 = sec1.replace(old_verification, new_verification)
start = sec1.index('Poniższe miejsca są przeznaczone na oryginalne wyniki z części 3.1.')
end = sec1.index('\\subsubsection*{Znaczenie wpisów}', start)
route_intro = r'''Poniżej zamieszczono pełne utrwalone wyniki \texttt{show ip route}
przed utworzeniem interfejsów loopback i uruchomieniem OSPF.
Zawierają odpowiednio 1, 3, 3, 3 i 2 wpisy Connected, zgodnie
z planem adresacji. Na każdym routerze brama ostatniej szansy
jest nieustawiona. IOS 12.4(25d) w tych wydrukach nie pokazuje
oddzielnych wpisów Local oznaczonych literą \texttt{L}.

'''
for router, line in [('R1', 111), ('R2', 116), ('R3', 115), ('R4', 174), ('R5', 115)]:
    route_intro += listing(router, line)
sec1 = sec1[:start] + route_intro + sec1[end:]
sec1 = sec1.replace('Potwierdzenie wykonania konfiguracji i zgodności wyników z tym\nopisem wymaga uzupełnienia raportu o rzeczywiste zapisy konsoli.',
                    'Zebrane wydruki CDP i początkowych tablic routingu potwierdzają\nzgodność bezpośrednich połączeń i podłączonych podsieci z planem.')
# Keep one configuration example; all five full final configurations remain in the raw logs.
config_start = sec1.index('\\subsection*{Konfiguracja interfejsów fizycznych}')
config_end = sec1.index('Na tym etapie konfiguracja', config_start)
example = re.search(r'\\subsubsection\*\{Router R1\}.*?\\end\{lstlisting\}',
                    sec1[config_start:config_end], re.S).group(0)
sec1 = sec1[:config_start] + r'''\subsection*{Konfiguracja interfejsów fizycznych}

Interfejsom przypisano adresy i maski z tabeli~\ref{tab:adresacja}
poleceniem \texttt{ip address}, a następnie aktywowano je za pomocą
\texttt{no shutdown}. Poniżej przedstawiono przykład konfiguracji R1.

''' + example + '\n\n' + sec1[config_end:]
# Optional unrecorded ping examples and the duplicate expected-route table are not observations.
ping_start = sec1.index('\\subsubsection*{Kontrola adresacji za pomocą ping}')
route_start = sec1.index('\\subsection*{Początkowe tablice routingu}', ping_start)
route_results = sec1.index('\\subsubsection*{Wydruki z routerów}', route_start)
sec1 = sec1[:ping_start] + r'''\subsection*{Początkowe tablice routingu}

Przed uruchomieniem OSPF na każdym routerze wykonano
\texttt{show ip route}. Wyniki zamieszczono poniżej.

''' + sec1[route_results:]

sec2 = r'''\section{Wstępna konfiguracja protokołu OSPF}

Na wszystkich routerach utworzono interfejs \texttt{Loopback0}
z adresami podanymi w planie i maską /32. Następnie uruchomiono
proces \texttt{ospf 1}, przypisując podsieci łączy fizycznych
do obszaru 0. Zastosowano maskę wildcard \texttt{0.0.0.3}
odpowiadającą podsieci /30. Przykład z konfiguracji R2:
\begin{lstlisting}
interface Loopback0
 ip address 192.168.0.2 255.255.255.255
router ospf 1
 network 192.168.11.0 0.0.0.3 area 0
 network 192.168.10.0 0.0.0.3 area 0
 network 192.168.10.4 0.0.0.3 area 0
\end{lstlisting}

\subsection*{Identyfikatory routerów i stan procesu}

\begin{table}[H]
\centering
\begin{tabular}{@{}llll@{}}
\toprule
Router & Router ID & Proces & Interfejsy w area 0 \\
\midrule
R1 & 192.168.0.1 & 1 & 1 \\
R2 & 192.168.0.2 & 1 & 3 \\
R3 & 192.168.0.3 & 1 & 3 \\
R4 & 192.168.0.4 & 1 & 3 \\
R5 & 192.168.0.5 & 1 & 2 \\
\bottomrule
\end{tabular}
\caption{Parametry potwierdzone przez show ip ospf przed zmianą typów sieci}
\end{table}

Identyfikatory odpowiadają adresom Loopback0 utworzonym przed
startem OSPF. W każdym odczycie widoczny jest jeden normalny
obszar BACKBONE(0), brak zewnętrznych LSA oraz 11 LSA w obszarze.
Jest to stan przed częścią 3.3, kiedy wszystkie sześć segmentów
Ethernet ma jeszcze typ broadcast.

W faktycznej konfiguracji adresów loopback nie objęto poleceniami
\texttt{network}. Służą one jako Router ID, lecz ich prefiksy /32
nie są rozgłaszane. Potwierdzają to tablice: każdy router ma
własną trasę Connected do Loopback0, ale nie ma tras OSPF
do pozostałych adresów \texttt{192.168.0.x}.

\subsection*{Wydruki show ip ospf}

'''
for router, line in [('R1', 154), ('R2', 180), ('R3', 149), ('R4', 210), ('R5', 153)]:
    sec2 += listing(router, line)
sec2 += r'''\subsection*{Tablice routingu po uruchomieniu OSPF}

'''
for router, line in [('R1', 206), ('R2', 228), ('R3', 201), ('R4', 253), ('R5', 203)]:
    sec2 += listing(router, line)
sec2 += r'''Wpisy \texttt{O} oznaczają trasy wewnątrzobszarowe uzyskane przez OSPF,
a \texttt{C} sieci bezpośrednio podłączone. Para \texttt{[110/20]}
oznacza dystans administracyjny 110 i koszt OSPF równy 20.
Za \texttt{via} podano adres następnego routera, dalej czas
od aktualizacji i interfejs wyjściowy.

R1 poznał pięć podsieci z puli \texttt{192.168.10.0/27}, wszystkie
przez R2 (\texttt{192.168.11.2}). Koszty wynoszą 20 lub 30.

R5 uzyskał trasę do \texttt{192.168.11.0/30} o koszcie 30
z dwiema drogami równoważnymi: przez R3 (\texttt{192.168.10.13})
i R4 (\texttt{192.168.10.17}).

Równoległe wiersze z tym samym
prefiksem i kosztem są informacją o równoważnych następnych skokach,
a nie o różnych sieciach docelowych.

'''

sec3 = r'''\section{Baza danych OSPF}

Na obu końcach łączy R2--R3, R2--R4, R4--R5 i R3--R5
ustawiono \texttt{ip ospf network point-to-point}.
Łącza R1--R2 i R3--R4 zachowały typ broadcast.
Wyniki z R5 po tej zmianie przedstawiono poniżej.

'''
sec3 += listing('R5', 296)
sec3 += r'''\textbf{Zakres utrwalonego wydruku Router LSA.}
W obu próbach wykonania \texttt{show ip ospf database router}
w części 3.3 zapis zawiera wyłącznie opis R1; szczegóły R2--R5
nie zostały utrwalone. Poniżej pokazano cały dostępny fragment.
Nie zastąpiono go wydrukiem z innego etapu.

'''
sec3 += listing('R5', 314)
sec3 += listing('R5', 338)
sec3 += r'''\subsection*{a. Dlaczego jest 5 Router LSA i 2 Network LSA?}

W obszarze 0 uczestniczy pięć routerów i każdy rozgłasza własny
Router LSA typu 1. Zestawienie zawiera pięć różnych Router ID
od \texttt{192.168.0.1} do \texttt{192.168.0.5}.
Network LSA typu 2 są generowane przez DR dla segmentów broadcast
z sąsiedztwem OSPF. Takie segmenty pozostały dwa: R1--R2 i R3--R4.
Cztery segmenty point-to-point nie wymagają wyboru DR i nie tworzą
Network LSA. W bazie widoczne jest zatem łącznie siedem LSA tych
dwóch typów, zamiast jedenastu z etapu 3.2.

\subsection*{b. Router LSA rozgłaszany przez R3}

W zestawieniu z części 3.3 R3 ma Router ID \texttt{192.168.0.3},
numer sekwencyjny \texttt{0x80000008}, sumę kontrolną
\texttt{0x00E748} i \texttt{Link count = 5}.
Nie oznacza to pięciu fizycznych interfejsów.
Dwa numerowane łącza point-to-point są opisywane zarówno przez
wskazanie sąsiedniego routera, jak i wpis podsieci typu stub;
trzecie łącze prowadzi do sieci tranzytowej broadcast
\cite{lsa-types}.

\textbf{Uzupełnienie z późniejszego odczytu.}
Szczegóły R3 są dostępne dopiero w pełnym wydruku z części 3.6,
zamieszczonym w tamtym podrozdziale. Jest to nowsza instancja LSA
\texttt{0x80000009}, a nie brakujący oryginalny wydruk z części 3.3.
Jej pięć opisów łączy przedstawia tabela poniżej; koszty interfejsów
R3 pozostały równe 10. Konfiguracja końcowa R3 potwierdza te same
typy i adresy jego trzech łączy.

\begin{table}[H]
\centering\small
\begin{tabularx}{\textwidth}{@{}lXl@{}}
\toprule
Typ opisu & Dane z późniejszego Router LSA R3 & Koszt \\
\midrule
Point-to-point & Sąsiad R5: 192.168.0.5; interfejs R3: 192.168.10.13 & 10 \\
Stub network & Podsieć 192.168.10.12/30 & 10 \\
Transit network & Adres DR: 192.168.10.9; interfejs R3: 192.168.10.9 & 10 \\
Point-to-point & Sąsiad R2: 192.168.0.2; interfejs R3: 192.168.10.2 & 10 \\
Stub network & Podsieć 192.168.10.0/30 & 10 \\
\bottomrule
\end{tabularx}
\caption{Budowa Router LSA R3 na podstawie późniejszego odczytu z części 3.6}
\end{table}

Opis odpowiada połączeniom R3--R5, R3--R2 i R3--R4.
Wpis stub w Router LSA opisuje tu prefiks łącza, a nie typ
obszaru OSPF. Analiza została oparta na późniejszym odczycie
z zachowaną informacją o jego pochodzeniu. Poniżej przytoczono
dokładny fragment dotyczący R3; pełny wydruk z tego samego
polecenia znajduje się w części 3.6.

% R3_EXCERPT

\subsection*{c. Zawartość obu Network LSA}

Pierwszy Network LSA ma Link State ID \texttt{192.168.10.9},
Advertising Router \texttt{192.168.0.3} i maskę /30.
Opisuje segment \texttt{192.168.10.8/30}; lista Attached Router
obejmuje R3 (\texttt{192.168.0.3}) oraz R4 (\texttt{192.168.0.4}).
Drugi ma Link State ID \texttt{192.168.11.1}, Advertising Router
\texttt{192.168.0.1}, maskę /30 i uczestników R1 oraz R2.
Opisuje więc segment \texttt{192.168.11.0/30}.
Oba zestawy uczestników i podsieci są zgodne z topologią.

\subsection*{d. Wybrane routery DR i przyczyna wyboru}

W chwili odczytu części 3.3 rolę DR pełniły \textbf{R1 na łączu R1--R2}
oraz \textbf{R3 na łączu R3--R4}. Dowodem są pola Advertising Router
obu Network LSA oraz adresy ich Link State ID, wskazujące interfejsy DR.

O wyborze decyduje priorytet interfejsu, a przy remisie Router ID.
W zapisach nie ma zmian priorytetu; domyślna wartość wynosi 1
\cite{neighbors}. Nie wolno jednak wywnioskować, że DR musiał zostać
router o najwyższym aktualnym ID. Wyboru nie wywłaszcza późniejsze
dołączenie routera z wyższym ID. Zaobserwowany wynik jest zgodny
z zachowaniem wcześniej wybranych DR; pełnej historii wyborów
nie zarejestrowano \cite{rfc2328}.

Po zmianie obszaru w 3.4 nastąpił nowy wybór na R1--R2:
Network LSA obszaru 1 wskazuje już R2 jako DR. Nie jest to
sprzeczne z wcześniejszym wynikiem z obszaru 0.

\subsection*{e. Odtworzenie topologii przez R5}

R5 łączy Router ID i opisy połączeń z Router LSA z listami
uczestników Network LSA. Powiązania point-to-point wskazują
bezpośrednio pary routerów, natomiast wpisy tranzytowe odsyłają
do segmentów opisanych przez DR. Prefiksy stub uzupełniają
adresację łączy. Z tych danych powstaje graf z kosztami,
na którym obliczane są najkrótsze ścieżki SPF \cite{rfc2328}.
Zrekonstruowane połączenia to R1--R2, R2--R3, R2--R4,
R3--R4, R3--R5 i R4--R5, zgodnie z rysunkiem instrukcji.

'''
sec3 = sec3.replace('% R3_EXCERPT', excerpt(
    'R5', 599, 637, 'show ip ospf database router', '3.6'))
sec3 = sec3.replace(r'{@{}lXl@{}}', r'{@{}l>{\raggedright\arraybackslash}Xl@{}}')

sec4 = r'''\section{Wieloobszarowy OSPF}

Na R1 i R2 usunięto przypisanie podsieci \texttt{192.168.11.0/30}
do obszaru 0 i dodano je do obszaru 1:
\begin{lstlisting}
router ospf 1
 no network 192.168.11.0 0.0.0.3 area 0
 network 192.168.11.0 0.0.0.3 area 1
\end{lstlisting}
R2 łączy teraz obszary 0 i 1, więc pełni rolę ABR.
W dzienniku R1 chwilowo wystąpił błąd niezgodności Area ID,
gdy zmieniono tylko jedną stronę łącza. Po zmianie R2 sąsiedztwo
ponownie osiągnęło stan FULL.

\subsection*{Bazy danych R1 i R5}

'''
sec4 += listing('R1', 255) + listing('R1', 278)
sec4 += listing('R5', 383) + listing('R5', 406)
sec4 += r'''R1 widzi w obszarze 1 dwa Router LSA (R1 i R2), jeden Network LSA
segmentu R1--R2 oraz pięć Summary Net LSA pochodzących od R2.
Nie otrzymuje szczegółowych opisów łączy R3--R5 z obszaru 0.
Summary LSA typu 3 przenosi prefiks, maskę i metrykę do sieci
innego obszaru, bez ujawniania jego pełnej topologii.

R2 rozgłasza do R1 podsieci \texttt{192.168.10.0/30}
i \texttt{192.168.10.4/30} z metryką 10,
a \texttt{192.168.10.8/30}, \texttt{192.168.10.12/30}
i \texttt{192.168.10.16/30} z metryką 20.
R1 dodaje koszt 10 do ABR i uzyskuje trasy o kosztach 20 i 30.
R5 widzi w obszarze 0 jeden Summary Net LSA dla
\texttt{192.168.11.0/30}, wygenerowany przez R2 z metryką 10.
Jego własna droga do R2 kosztuje 20, zatem koszt tej trasy wynosi 30.

\textbf{Pozostałości w zarejestrowanej bazie R5.}
Odczyt R5 nadal zawiera stary Router LSA R1 i Network LSA
\texttt{192.168.11.1} w obszarze 0, oba z wcześniejszymi numerami
sekwencyjnymi i wiekiem 1201 sekund. Nie należy traktować ich
jako dowodu aktualnego udziału R1 w backbone. Są to pozostałości
poprzedniego stanu; późniejszy odczyt w 3.6 jawnie oznacza
rozgłaszającego R1 jako \texttt{not-reachable}. Samo istnienie LSA
w bazie nie oznacza instalacji trasy. Wygaszanie LSA i obliczanie
osiągalnego grafu są odrębnymi mechanizmami; MaxAge wynosi 3600 s
\cite{rfc2328}.

\subsection*{Tablice routingu wszystkich routerów}

'''
for router, line in [('R1', 354), ('R2', 290), ('R3', 255), ('R4', 302), ('R5', 437)]:
    sec4 += listing(router, line)
sec4 += r'''Na R1 trasy do pięciu podsieci obszaru 0 zmieniły oznaczenie
z \texttt{O} na \texttt{O IA}; prefiks, następny skok i koszty
pozostały zgodne z wcześniejszą adresacją. R3--R5 widzą
\texttt{192.168.11.0/30} jako trasę międzyobszarową.
Na R2 podsieć R1--R2 nadal jest Connected, ponieważ router
ma w niej własny aktywny interfejs. Oznaczenie IA nie dotyczy
więc tego lokalnego wpisu R2.

'''

sec5 = r'''\section{Koszty łącza OSPF}

\subsection*{Łączność przed zmianą kosztu}

Na R4 wykonano dwie próby ping do \texttt{192.168.11.1}
(Ethernet0/0 routera R1). Obie zakończyły się odpowiedzią
na wszystkie pięć pakietów:

'''
sec5 += listing('R4', 327, False) + listing('R4', 336, False)
sec5 += r'''Znaki \texttt{!!!!!} i skuteczność 100\% potwierdzają osiągalność.
Pakiety ICMP miały długość 100 bajtów, a limit oczekiwania 2 s.
Wartości min/avg/max opisują czas podróży pakietu i odpowiedzi.
Wahania opóźnień w środowisku emulowanym nie są pomiarem
przepustowości łącza.

\textbf{Brak pierwotnego pomiaru traceroute przed zmianą.}
W początkowym przebiegu części 3.5 nie zapisano tego wyniku.
Na podstawie tablicy
routingu R4 z części 3.4 można przewidzieć drogę R4--R2--R1,
ale jest to wniosek z tablicy, a nie zarejestrowany traceroute.
Dodatkowy pomiar po ponownym obniżeniu kosztu opisano osobno
na końcu tego podrozdziału.

\subsection*{Przepustowość i koszt początkowy}

'''
sec5 += listing('R2', 317) + listing('R2', 324) + listing('R2', 340)
sec5 += r'''Interfejs Ethernet0/1 routera R2 ma parametr \texttt{BW 10000 Kbit/sec},
czyli 10 Mb/s. Przy domyślnej referencji 100 Mb/s koszt wynosi
\(100/10=10\), co potwierdza odczyt \texttt{Cost: 10}
\cite{ospf-faq}. Parametr BW służy obliczaniu metryki;
nie jest wynikiem testu rzeczywistej szybkości przesyłania.

W tablicy R1 z części 3.4 trasy do podsieci bezpośrednio
podłączonych do R2 mają koszt \(10+10=20\),
a do kolejnych segmentów koszt \(10+10+10=30\).
Suma obejmuje koszt wyjścia z kolejnych routerów do docelowej podsieci.

\subsection*{Zmiana kosztu na obu końcach R2--R4}

Na interfejsach Ethernet0/1 R2 i R4 ustawiono:
\begin{lstlisting}
ip ospf cost 100
\end{lstlisting}
Poniższe wyniki potwierdzają koszt 100 po obu stronach;
pozostałe interfejsy nadal mają koszt 10.

'''
sec5 += listing('R2', 357) + listing('R4', 362)
sec5 += r'''\subsection*{Łączność i droga po zmianie kosztu}

'''
sec5 += listing('R4', 367, False) + listing('R4', 381, False) + listing('R4', 388)
sec5 += r'''Obie próby po zmianie również dały 100\% odpowiedzi.
Traceroute pokazuje kolejno \texttt{192.168.10.9} (R3),
\texttt{192.168.10.1} (R2) i \texttt{192.168.11.1} (R1),
czyli drogę \textbf{R4--R3--R2--R1}. Każdy wiersz odpowiada
kolejnemu skokowi, a trzy podane czasy trzem próbom.

Nowa droga ma koszt \(10+10+10=30\), natomiast wariant
R4--R2--R1 kosztuje \(100+10=110\).
OSPF wybiera więc dłuższą pod względem liczby skoków drogę
o niższej sumie kosztów. Zmiana kosztu interfejsu nadpisuje
wartość wyliczoną z BW, bez zmiany samego parametru przepustowości
\cite{ospf-faq}.

'''

sec5 += r'''\subsection*{Dodatkowy pomiar po ponownym obniżeniu kosztu}

W uzupełnionym dzienniku R4, już po konfiguracji redystrybucji,
usunięto ręcznie ustawiony koszt poleceniem
\texttt{no ip ospf cost 100} na Ethernet0/1 i wykonano kolejny
traceroute. Przy niezmienionym parametrze BW przywraca to
automatyczny koszt 10. Wynik jest następujący:

'''
sec5 += listing('R4', 534)
sec5 += r'''Pierwszy skok, \texttt{192.168.10.5}, to R2,
a drugi, \texttt{192.168.11.1}, to R1. Zapis potwierdza więc
bezpośrednią drogę \textbf{R4--R2--R1} po obniżeniu kosztu
wyjścia R4 w stronę R2.

Nie jest to pierwotny pomiar sprzed części 3.5. Dostarczone
dzienniki nie pokazują przywrócenia OSPF na R1--R2 przed tą próbą;
końcowe konfiguracje nadal zawierają RIP i redystrybucję na R2.
W związku z tym wyniku nie przedstawiono jako odtworzenia
identycznych warunków wcześniejszego etapu wieloobszarowego OSPF.

W obu wariantach wybór drogi można wyjaśnić kosztem dojścia
z R4 do R2: przy koszcie Ethernet0/1 równym 10 bezpośrednia
droga ma koszt 10, a droga przez R3 koszt \(10+10=20\).
W wariancie wieloobszarowego OSPF do obu dróg dochodzi ten sam
koszt 10 podsieci R1--R2, co daje odpowiednio 20 i 30.
W wariancie redystrybucji podsieć docelowa ma zewnętrzną
metrykę E2 równą 100; dojście do rozgłaszającego ją ASBR R2
nadal wybierane jest według wewnętrznych kosztów OSPF
\cite{external-routes}. Dlatego także przy pozostawionym RIP
możliwy i zgodny z metrykami jest zaobserwowany przebieg
\texttt{192.168.10.5} -- \texttt{192.168.11.1}.
Powtórny pomiar potwierdza więc wybór bezpośredniego łącza
po obniżeniu jego kosztu, przy zachowaniu powyższego zastrzeżenia
dotyczącego warunków eksperymentu.

W nowych zapisach R2 i R4 po usunięciu ręcznego kosztu
ponownie ustawiono \texttt{ip ospf cost 100}.
Ostatnie pełne \texttt{show running-config} każdego z tych
routerów potwierdza zatem końcowy koszt 100 na Ethernet0/1.

'''

sec6 = r'''\section{Redystrybucja tras}

Na R1 usunięto proces OSPF i uruchomiono RIP w wersji 2
dla sieci \texttt{192.168.11.0}. R2 pozostał routerem OSPF
w obszarze 0, a na łączu do R1 uruchomił RIP. Konfiguracja R2
obejmuje dwukierunkową redystrybucję:
\begin{lstlisting}
router ospf 1
 redistribute rip subnets
 network 192.168.10.0 0.0.0.3 area 0
 network 192.168.10.4 0.0.0.3 area 0
 default-metric 100
router rip
 version 2
 redistribute ospf 1
 network 192.168.11.0
 default-metric 2
\end{lstlisting}
Jest to fragment końcowego \texttt{show running-config} R2.
Metryka 100 obowiązuje przy imporcie do OSPF, a 2 przy imporcie do RIP.

\subsection*{Tablice routingu R1 i R5}

'''
sec6 += listing('R1', 391) + listing('R5', 471)
sec6 += r'''R1 otrzymał trasę \texttt{R 192.168.10.0/24 [120/2]}
przez \texttt{192.168.11.2}. Litera R oznacza RIP,
120 jest dystansem administracyjnym, a 2 metryką RIP.
Zaobserwowano jeden prefiks /24, a nie pięć osobnych /30.
Jest to zgodne z domyślną automatyczną sumaryzacją RIPv2
przy przekroczeniu granicy sieci klasowej; w końcowej konfiguracji
nie ma \texttt{no auto-summary} \cite{rip-ref}.

Na R5 sieć \texttt{192.168.11.0/30} ma teraz oznaczenie
\texttt{O E2} i parametry \texttt{[110/100]}.
Jest to trasa zewnętrzna OSPF typu 2. Jej wyświetlana metryka 100
jest kosztem zewnętrznym nadanym przy redystrybucji,
bez doliczenia wewnętrznego kosztu dojścia do ASBR.
Koszt wewnętrzny nadal ma znaczenie przy wyborze drogi do punktu
przekazania ruchu \cite{external-routes}.
Następny skok \texttt{192.168.10.13} wskazuje R3;
droga do R2 przez R4 została obciążona kosztem 100.

\subsection*{Baza OSPF i zewnętrzny LSA na R5}

'''
sec6 += listing('R5', 493) + listing('R5', 516)
sec6 += r'''W bazie pojawił się LSA typu 5 dla \texttt{192.168.11.0},
rozgłaszany przez \texttt{192.168.0.2}.
Szczegóły potwierdzają maskę /30, Metric Type 2 i Metric 100.
Forward Address \texttt{0.0.0.0} oznacza kierowanie ruchu
do rozgłaszającego ASBR, a tag zewnętrzny wynosi 0.

Stare wpisy R1 w obszarze 0 nadal występują w utrwalonym
zestawieniu. Szczegółowy wydruk poniżej oznacza jednak R1 jako
\texttt{Adv Router is not-reachable}; nie stanowią one aktualnej
trasy wewnętrznej do R1. Aktywna trasa do jego podsieci pochodzi
teraz z zewnętrznego LSA R2.

\subsection*{Router LSA i identyfikacja ASBR}

'''
sec6 += listing('R5', 538)
sec6 += r'''Router LSA o Link State ID i Advertising Router
\texttt{192.168.0.2} zawiera jawne oznaczenie
\texttt{AS Boundary Router}. ASBR jest zatem \textbf{R2}.
Jego opis obejmuje łącze do R4 z kosztem 100 i do R3 z kosztem 10,
każde wraz z opisem odpowiedniej podsieci stub.
R1 po wyłączeniu OSPF nie jest ASBR; uczestniczy wyłącznie w RIP.

'''

sec7 = r'''\section{Uwagi końcowe}

Zebrano pliki \texttt{R1.txt}, \texttt{R2.txt}, \texttt{R3.txt},
\texttt{R4.txt} i \texttt{R5.txt}. Każdy zawiera końcowy wynik
\texttt{show running-config}. Kopie źródłowych zapisów konsoli
zachowano bez zmian w katalogu \texttt{wyniki/konsola}.

Końcowy stan konfiguracji jest następujący: R1 używa RIPv2,
R2 prowadzi redystrybucję RIP--OSPF, a R3--R5 pracują w OSPF
w obszarze 0. Koszt Ethernet0/1 na R2 i R4 wynosi 100.
Wszystkie routery zachowały własne adresy Loopback0.

\subsection*{Ograniczenia zebranych danych}

W części 3.3 utrwalony szczegółowy wydruk Router LSA obejmuje
tylko R1. Analizę budowy LSA R3 uzupełniono opisanym wprost
późniejszym odczytem z 3.6. Pierwotnej próby traceroute sprzed
zmiany kosztu w 3.5 nie utrwalono; początkową drogę wywnioskowano
z tablicy routingu. Zapisano natomiast wynik po zmianie kosztu
oraz dodatkowy traceroute po ponownym jego obniżeniu, wykonany
już po wdrożeniu RIP. Warunki tej dodatkowej próby opisano
oddzielnie, bez utożsamiania jej z pierwotnym pomiarem.

Materiały do oddania obejmują raport w formacie PDF oraz pięć
kompletnych zapisów konsoli. Nazwa archiwum zgodna z instrukcją:
\texttt{TD\_2026Z\_Lazouski.zip}.

\begin{thebibliography}{9}
\raggedright
\bibitem{instrukcja}
Instytut Telekomunikacji Politechniki Warszawskiej,
\emph{Laboratorium sieci IP. Konfigurowanie podstawowych aspektów
protokołu routingu OSPF}, XI.2024, punkty 3.1--3.7.

\bibitem{logi}
Zapisy sesji terminalowych \texttt{R1.txt}--\texttt{R5.txt},
dostarczone przez autorów sprawozdania.

\bibitem{lsa-types}
Cisco Live, \emph{OSPF LSA Types Made Simple},
\url{https://www.ciscolive.com/c/dam/r/ciscolive/global-event/docs/2025/pdf/CISCOU-2058.pdf}.

\bibitem{neighbors}
Cisco, \emph{Understand Show IP OSPF Neighbor Command Output},
\url{https://www.cisco.com/c/en/us/support/docs/ip/open-shortest-path-first-ospf/13688-16.html}.

\bibitem{rfc2328}
J.~Moy, \emph{OSPF Version 2}, RFC 2328,
\url{https://www.rfc-editor.org/rfc/rfc2328.html},
rozdziały 9.4, 14 i 16.

\bibitem{ospf-faq}
Cisco, \emph{Review OSPF Frequently Asked Questions},
\url{https://www.cisco.com/c/en/us/support/docs/ip/open-shortest-path-first-ospf/9237-9.html}.

\bibitem{rip-ref}
Cisco, \emph{Cisco IOS IP Routing: RIP Command Reference},
hasło auto-summary,
\url{https://www.cisco.com/c/en/us/td/docs/ios-xml/ios/iproute_rip/command/irr-cr-book/irr-cr-rip.html}.

\bibitem{external-routes}
Cisco, \emph{OSPF Type-5 Route Calculation Configuration Example},
\url{https://www.cisco.com/c/en/us/support/docs/ip/open-shortest-path-first-ospf/118799-configure-ospf-00.html}.
\end{thebibliography}

\end{document}
'''
sec7 = sec7.replace('\n\\url{', '\n\\par\\url{')

new = prefix + sec1 + sec2 + sec3 + sec4 + sec5 + sec6 + sec7
new = new.replace(';', ',')
target.write_text(new, encoding='utf-8')
(ROOT / 'Laba3').write_text(new, encoding='utf-8')
out = ROOT / 'wyniki' / 'konsola'
out.mkdir(parents=True, exist_ok=True)
for router in logs:
    shutil.copyfile(SOURCE_FILES[router], out / f'{router}.txt')
(ROOT / 'wyniki' / 'indeks_wydrukow.json').write_text(
    json.dumps(evidence, ensure_ascii=False, indent=2), encoding='utf-8')
with zipfile.ZipFile(ROOT / 'Laba3_LaTeX_i_logi.zip', 'w', compression=zipfile.ZIP_DEFLATED) as z:
    z.write(target, 'Laba3.tex')
    for router in logs:
        z.write(out / f'{router}.txt', f'wyniki/konsola/{router}.txt')
    z.write(ROOT / 'wyniki' / 'indeks_wydrukow.json', 'wyniki/indeks_wydrukow.json')
print(f'Updated {target.name}: {len(new.splitlines())} lines; {len(evidence)} source excerpts.')
print('Saved five unchanged console logs and Laba3_LaTeX_i_logi.zip (LaTeX sources and logs; no PDF).')
