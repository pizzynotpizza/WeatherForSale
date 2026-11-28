# รวมรายงานเป็นไฟล์เดียว: ฝังรูปเป็น base64 ลงใน HTML แล้วพิมพ์เป็น PDF ด้วย Microsoft Edge
import base64, io, os, re, subprocess, sys
here = os.path.dirname(os.path.abspath(__file__))
src = io.open(os.path.join(here, 'report_src.html'), encoding='utf-8').read()
def embed(m):
    path = os.path.join(here, m.group(1))
    data = base64.b64encode(open(path, 'rb').read()).decode()
    return 'src="data:image/jpeg;base64,' + data + '"'
out = re.sub(r'src="(images/[^"]+)"', embed, src)
html = os.path.join(here, 'WeatherForSale_Report.html')
io.open(html, 'w', encoding='utf-8').write(out)
edge = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'
pdf = os.path.join(here, 'WeatherForSale_Report.pdf')
subprocess.run([edge, '--headless', '--disable-gpu', '--no-pdf-header-footer', '--print-to-pdf=' + pdf, 'file:///' + html.replace(chr(92), '/')], check=False, timeout=180)
print('html', os.path.getsize(html), 'pdf', os.path.getsize(pdf) if os.path.exists(pdf) else 'missing')
