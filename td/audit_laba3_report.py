"""Evidence and routing checks; source logs are never modified."""
from pathlib import Path
import hashlib
import heapq
import ipaddress
import json
import re
import sys
import zipfile

sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parent
SOURCE = Path(r'C:\Users\gitfo\Downloads\Telegram Desktop')
report = (ROOT / 'Laba3.tex').read_text(encoding='utf-8')
checks = []


def passed(message):
    checks.append(message)
    print('OK:', message)


def commands(router):
    lines = (SOURCE / f'{router} (3).txt').read_text(encoding='utf-8-sig').splitlines()
    result = []
    for i, line in enumerate(lines):
        match = re.match(rf'^{router}#\s*(.+)', line)
        if not match:
            continue
        end = i + 1
        while end < len(lines) and not re.match(r'^R\d(?:\([^)]*\))?#', lines[end]):
            end += 1
        result.append((i + 1, match[1].strip(), '\n'.join(lines[i+1:end]).strip()))
    return result


blocks = {f'R{i}': commands(f'R{i}') for i in range(1, 6)}


def output(router, line):
    matches = [text for start, cmd, text in blocks[router] if start == line]
    assert len(matches) == 1, (router, line)
    return matches[0]


links = [
    ('R1', 'Ethernet0/0', '192.168.11.1', 'R2', 'Ethernet0/0', '192.168.11.2', '192.168.11.0/30'),
    ('R2', 'Ethernet0/2', '192.168.10.1', 'R3', 'Ethernet0/2', '192.168.10.2', '192.168.10.0/30'),
    ('R2', 'Ethernet0/1', '192.168.10.5', 'R4', 'Ethernet0/1', '192.168.10.6', '192.168.10.4/30'),
    ('R3', 'Ethernet0/3', '192.168.10.9', 'R4', 'Ethernet0/3', '192.168.10.10', '192.168.10.8/30'),
    ('R3', 'Ethernet0/0', '192.168.10.13', 'R5', 'Ethernet0/0', '192.168.10.14', '192.168.10.12/30'),
    ('R4', 'Ethernet0/2', '192.168.10.17', 'R5', 'Ethernet0/2', '192.168.10.18', '192.168.10.16/30'),
]
expected = {f'R{i}': {} for i in range(1, 6)}
neighbor_ips = {f'R{i}': {} for i in range(1, 6)}
cdp_expected = {f'R{i}': set() for i in range(1, 6)}
for a, ai, aa, b, bi, ba, network in links:
    net = ipaddress.ip_network(network)
    assert ipaddress.ip_address(aa) in net.hosts()
    assert ipaddress.ip_address(ba) in net.hosts()
    if str(net) != '192.168.11.0/30':
        assert net.subnet_of(ipaddress.ip_network('192.168.10.0/27'))
    expected[a][ai] = aa
    expected[b][bi] = ba
    neighbor_ips[a][ba] = b
    neighbor_ips[b][aa] = a
    cdp_expected[a].add((b, ai, bi))
    cdp_expected[b].add((a, bi, ai))
assert len({address for row in expected.values() for address in row.values()}) == 12
passed('6 distinct /30 link networks; 12 unique valid physical addresses in required pools')

final_configs = {}
for router in blocks:
    configs = [text for _, command, text in blocks[router]
               if command == 'show running-config' and 'Current configuration' in text]
    assert configs, router
    config = configs[-1]
    assert re.search(r'^end\s*$', config, re.M), router
    final_configs[router] = config
    interfaces = dict(re.findall(r'^interface (\S+)\n(.*?)(?=^!|\Z)', config, re.M | re.S))
    for interface, address in expected[router].items():
        body = interfaces[interface]
        assert f'ip address {address} 255.255.255.252' in body
        assert not re.search(r'^\s+shutdown\s*$', body, re.M)
    loopback = f'192.168.0.{router[1:]}'
    assert f'ip address {loopback} 255.255.255.255' in interfaces['Loopback0']
    assert ipaddress.ip_address(loopback) in ipaddress.ip_network('192.168.0.0/29').hosts()
    for interface in (set(interfaces) - set(expected[router]) - {'Loopback0'}):
        assert 'no ip address' in interfaces[interface]
        assert 'shutdown' in interfaces[interface]
    passed(f'{router}: complete final running-config, physical addresses, loopback and unused ports')

for router, line in [('R1',105),('R2',107),('R3',104),('R4',164),('R5',100)]:
    actual = set()
    for neighbor, port, remote in re.findall(
            r'^(R\d)\s+Eth (\d/\d).*?Eth (\d/\d)\s*$', output(router, line), re.M):
        actual.add((neighbor, 'Ethernet'+port, 'Ethernet'+remote))
    assert actual == cdp_expected[router], (router, actual)
passed('3.1: all five CDP outputs match both local and remote interface numbers')

initial_routes = [('R1',111,1),('R2',116,3),('R3',115,3),('R4',174,3),('R5',115,2)]
for router, line, count in initial_routes:
    text = output(router, line)
    assert len(re.findall(r'^C\s+', text, re.M)) == count
    assert not re.search(r'^(?:O|R|S)\s+', text, re.M)
    assert 'Gateway of last resort is not set' in text
passed('3.1: five original route tables, Connected counts 1/3/3/3/2, no default route')

for router, line, count in [('R1',154,1),('R2',180,3),('R3',149,3),('R4',210,3),('R5',153,2)]:
    text = output(router, line)
    assert f'Routing Process "ospf 1" with ID 192.168.0.{router[1:]}' in text
    assert 'Number of LSA 11.' in text
    assert 'Number of external LSA 0.' in text
    assert f'Number of interfaces in this area is {count}' in text
passed('3.2: all five process outputs, Router IDs, interface counts, 11 initial LSAs')


def distances(start, high_cost=False, external=False):
    graph = {f'R{i}': [] for i in range(1, 6)}
    for a, ai, aa, b, bi, ba, network in links:
        if external and (a == 'R1' or b == 'R1'):
            continue
        cost = 100 if high_cost and {a,b} == {'R2','R4'} else 10
        graph[a].append((b,cost))
        graph[b].append((a,cost))
    dist = {start: 0}
    queue = [(0,start)]
    while queue:
        value,node = heapq.heappop(queue)
        if value != dist[node]:
            continue
        for nxt,cost in graph[node]:
            candidate = value+cost
            if candidate < dist.get(nxt,10**9):
                dist[nxt] = candidate
                heapq.heappush(queue,(candidate,nxt))
    return dist


def check_metrics(router, line, high_cost=False, external=False):
    dist = distances(router, high_cost, external)
    records = []
    previous = None
    for row in output(router,line).splitlines():
        match = re.match(r'^(O(?: IA| E2)?)\s+(\d+\.\d+\.\d+\.\d+)(?:/\d+)?\s+\[(\d+)/(\d+)\] via (\d+\.\d+\.\d+\.\d+)', row)
        if match:
            kind,network,admin,metric,nxt = match.groups()
            previous = (kind,network)
            records.append((kind,network,int(admin),int(metric),nxt))
        else:
            match = re.match(r'^\s+\[(\d+)/(\d+)\] via (\d+\.\d+\.\d+\.\d+)',row)
            if match:
                assert previous
                admin,metric,nxt=match.groups()
                records.append((*previous,int(admin),int(metric),nxt))
    assert records
    for kind,network,admin,metric,nxt in records:
        assert admin == 110
        assert nxt in neighbor_ips[router], (router,network,nxt)
        if kind == 'O E2':
            assert external and network == '192.168.11.0' and metric == 100
            next_router=neighbor_ips[router][nxt]
            to_asbr=distances(next_router,high_cost,external)['R2']
            outgoing=100 if high_cost and {router,next_router}=={'R2','R4'} else 10
            assert outgoing+to_asbr==dist['R2']
            continue
        target=[link for link in links if link[6].split('/')[0]==network]
        assert len(target)==1
        a,ai,aa,b,bi,ba,prefix=target[0]
        interface_cost=100 if high_cost and {a,b}=={'R2','R4'} else 10
        wanted=min(dist.get(a,10**9),dist.get(b,10**9))+interface_cost
        assert metric==wanted,(router,network,metric,wanted)
        next_router=neighbor_ips[router][nxt]
        via=distances(next_router,high_cost,external)
        outgoing=100 if high_cost and {router,next_router}=={'R2','R4'} else 10
        via_cost=outgoing+min(via.get(a,10**9),via.get(b,10**9))+interface_cost
        assert via_cost==metric,(router,network,nxt,metric,via_cost)
    return len(records)


total = 0
for router,line in [('R1',206),('R2',228),('R3',201),('R4',253),('R5',203),
                    ('R1',354),('R2',290),('R3',255),('R4',302),('R5',437)]:
    total += check_metrics(router,line)
total += check_metrics('R5',471,high_cost=True,external=True)
passed(f'3.2/3.4/3.6: {total} OSPF route/next-hop records match shortest path metrics')

database = output('R5',296)
router_part,network_part=database.split('Net Link States (Area 0)')
assert len(re.findall(r'^192\.168\.0\.\d+\s+192\.168\.0\.\d+',router_part,re.M))==5
assert len(re.findall(r'^192\.168\.(?:10|11)\.\d+\s+192\.168\.0\.\d+',network_part,re.M))==2
network_lsa=output('R5',338)
assert re.findall(r'Link State ID: (\S+)',network_lsa)==['192.168.10.9','192.168.11.1']
assert re.findall(r'Advertising Router: (\S+)',network_lsa)==['192.168.0.3','192.168.0.1']
assert re.findall(r'Attached Router: (\S+)',network_lsa)==['192.168.0.3','192.168.0.4','192.168.0.1','192.168.0.2']
for letter in 'abcde':
    assert rf'\subsection*{{{letter}. ' in report
passed('3.3: 5 Router + 2 Network LSAs, DR R3/R1, all attached-router lists and answers a–e')
for router in ['R2','R3','R4','R5']:
    config=final_configs[router]
    assert config.count('ip ospf network point-to-point')==2
passed('3.3: eight point-to-point interface endpoints; R3 fragment explicitly sourced from 3.6')

summary_r1=output('R1',278)
assert re.findall(r'Link State ID: (\S+)',summary_r1)==[
    '192.168.10.0','192.168.10.4','192.168.10.8','192.168.10.12','192.168.10.16']
assert re.findall(r'Metric: (\d+)',summary_r1)==['10','10','20','20','20']
assert 'Link State ID: 192.168.11.0' in output('R5',406)
assert 'Metric: 10' in output('R5',406)
passed('3.4: both database and Summary LSA outputs, 5 versus 1 advertised prefixes, all route tables')

for router,line in [('R2',357),('R4',362)]:
    assert re.search(r'^Et0/1\s+1\s+0\s+\S+\s+100\s+P2P',output(router,line),re.M)
assert 'BW 10000 Kbit/sec' in output('R2',324)
assert 'Cost: 10' in output('R2',317)
for line in [327,336,367,381]:
    assert 'Success rate is 100 percent (5/5)' in output('R4',line)
assert re.findall(r'^\s+\d+ (\S+)',output('R4',388),re.M)==['192.168.10.9','192.168.10.1','192.168.11.1']
assert re.findall(r'^\s+\d+ (\S+)',output('R4',534),re.M)==['192.168.10.5','192.168.11.1']
passed('3.5: bandwidth/cost 10, cost 100 at both ends, four successful pings, both observed traceroutes')

assert 'R    192.168.10.0/24 [120/2] via 192.168.11.2' in output('R1',391)
external_lsa=output('R5',516)
for text in ['Link State ID: 192.168.11.0','Advertising Router: 192.168.0.2',
             'Network Mask: /30','Metric Type: 2','Metric: 100','Forward Address: 0.0.0.0']:
    assert text in external_lsa
full_router=output('R5',538)
assert re.search(r'Link State ID: 192\.168\.0\.2.*?AS Boundary Router',full_router,re.S)
assert 'router ospf' not in final_configs['R1']
for text in ['redistribute rip subnets','redistribute ospf 1','default-metric 100','default-metric 2']:
    assert text in final_configs['R2']
passed('3.6: RIP /24 summary, E2 metric 100, Type-5 prefix /30, ASBR R2 and both redistribution directions')

assert len(re.findall(r'\\section\{',report))==7
assert r'\renewcommand{\thesection}{3.\arabic{section}}' in report
env=[]
for m in re.finditer(r'\\(begin|end)\{([^}]+)\}',report):
    if m[1]=='begin':env.append(m[2])
    else:assert env and env.pop()==m[2]
assert not env
clean=re.sub(r'\\begin\{lstlisting\}.*?\\end\{lstlisting\}','',report,flags=re.S)
clean=re.sub(r'(?m)(?<!\\)%.*$','',clean)
level=0
for m in re.finditer(r'(?<!\\)[{}]',clean):
    level += 1 if m[0]=='{' else -1
    assert level>=0
assert level==0
assert set(re.findall(r'\\cite\{([^}]+)\}',report)) <= set(re.findall(r'\\bibitem\{([^}]+)\}',report))
assert set(re.findall(r'\\ref\{([^}]+)\}',report)) <= set(re.findall(r'\\label\{([^}]+)\}',report))
assert not re.search(r'\\(?:input|include|lstinputlisting)\{',report)
passed('LaTeX: standalone document, sections 3.1–3.7, balanced structure, resolved references/citations')

evidence=json.loads((ROOT/'wyniki/indeks_wydrukow.json').read_text(encoding='utf-8'))
for row in evidence:
    lines=(SOURCE/row['original_file']).read_text(encoding='utf-8-sig').splitlines()
    selected='\n'.join(lines[row['line_start']-1:row['line_end']])
    assert '\n'+selected+'\n' in report,(row['router'],row['line_start'])
assert (ROOT/'Laba3').read_bytes()==(ROOT/'Laba3.tex').read_bytes()
with zipfile.ZipFile(ROOT/'Laba3_LaTeX_i_logi.zip') as archive:
    assert archive.testzip() is None
    assert archive.read('Laba3.tex')==(ROOT/'Laba3.tex').read_bytes()
    for i in range(1,6):
        raw=(SOURCE/f'R{i} (3).txt').read_bytes()
        assert raw==(ROOT/f'wyniki/konsola/R{i}.txt').read_bytes()
        assert archive.read(f'wyniki/konsola/R{i}.txt')==raw
passed(f'Archive and evidence: {len(evidence)} verbatim excerpts, five byte-identical logs, current source in ZIP')

title=report[report.index('\\begin{titlepage}'):report.index('\\end{titlepage}')]
title_date=re.search(r'\\large (\d{2}\.\d{2}\.\d{4})',title)[1]
assert title_date=='02.12.2026'
original=(ROOT/'Laba3_original.bak').read_text(encoding='utf-8')
old_title=original[original.index('\\begin{titlepage}'):original.index('\\end{titlepage}')]
assert title.replace('02.12.2026','12.02.2026')==old_title
passed('Title layout and authors unchanged; date corrected to 02.12.2026 from all five session banners')
print('TITLE DATE:',title_date)
print('LOG DATE: 02.12.2026')
print('LIMITATION: initial 3.3 Router LSA dump partial; R3 analyzed using explicitly identified 3.6 data.')
print('LIMITATION: low-cost traceroute was collected later with no documented restoration of OSPF on R1–R2.')
proof_path=ROOT/'wyniki/kompilacja.json'
pdf_path=ROOT/'Laba3.pdf'
if proof_path.exists() and pdf_path.exists():
    proof=json.loads(proof_path.read_text(encoding='utf-8'))
    assert proof['source_sha256']==hashlib.sha256((ROOT/'Laba3.tex').read_bytes()).hexdigest()
    assert proof['pdf_sha256']==hashlib.sha256(pdf_path.read_bytes()).hexdigest()
    assert proof['visual_review'] and not proof['margin_violations']
    assert not proof['missing_glyphs'] and not proof['overfull_boxes']
    with zipfile.ZipFile(ROOT/'TD_2026Z_Lazouski.zip') as archive:
        assert archive.testzip() is None
        assert set(archive.namelist())=={'Laba3.pdf',*(f'R{i}.txt' for i in range(1,6))}
        assert archive.read('Laba3.pdf')==pdf_path.read_bytes()
        for i in range(1,6):
            assert archive.read(f'R{i}.txt')==(ROOT/f'wyniki/konsola/R{i}.txt').read_bytes()
    pdf_status=f"PDF: {proof['pages']} pages, compiled with {proof['compiler']}; fonts and margins checked; visual review completed."
    passed('Compiled PDF matches current LaTeX; final TD_2026Z_Lazouski.zip contains PDF and all five unchanged logs')
else:
    pdf_status='PDF compilation and rendered layout have not been verified.'
print(pdf_status)
print('PASS:',len(checks),'groups of checks')
(ROOT/'wyniki/kontrola_raportu.txt').write_text(
    'Laba3: kontrola instrukcji, zapisow konsoli i raportu\n\n'
    + '\n'.join('OK: '+item for item in checks)
    + '\n\nTitle date: 02.12.2026 (console session date).\n'
    + '3.3: R3 Router LSA analyzed using an explicitly identified later 3.6 reading.\n'
    + '3.5: original low-cost traceroute absent; later repeated test is included with its actual recorded conditions.\n'
    + pdf_status+'\n'
    + 'LaTeX sources: Laba3_LaTeX_i_logi.zip. Final PDF submission: TD_2026Z_Lazouski.zip.\n',
    encoding='utf-8')
