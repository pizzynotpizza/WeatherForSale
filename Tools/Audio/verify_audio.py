from pathlib import Path
import json, subprocess, csv, re, numpy as np
root=Path(__file__).resolve().parents[2]; folder=root/'Assets/Audio'
rows=[]
for p in sorted(folder.rglob('*')):
 if p.suffix not in ['.wav','.ogg']:continue
 r=subprocess.run(['ffmpeg','-v','error','-i',str(p),'-f','f32le','-ac','2','-ar','44100','-'],capture_output=True)
 x=np.frombuffer(r.stdout,dtype='<f4')
 if r.returncode or not len(x):raise RuntimeError(str(p)+r.stderr.decode())
 peak=20*np.log10(max(float(np.max(np.abs(x))),1e-10)); active=np.flatnonzero(np.abs(x)>10**(-50/20))
 metrics=subprocess.run(['ffmpeg','-hide_banner','-i',str(p),'-af','loudnorm=I=-14:TP=-1.5:LRA=11:print_format=json','-f','null','-'],capture_output=True,text=True).stderr
 match=re.search(r'\{\s*"input_i".*?\}',metrics,re.S)
 loud=json.loads(match.group()) if match else {}
 rows.append([str(p.relative_to(root)),len(x)/88200,round(peak,2),loud.get('input_i'),loud.get('input_tp'),active[0]/88200 if len(active) else -1,(len(x)-1-active[-1])/88200 if len(active) else -1,float(max(abs(x[0]-x[-2]),abs(x[1]-x[-1])))])
with (folder/'MasteringQA.csv').open('w',newline='',encoding='utf-8') as f:
 w=csv.writer(f);w.writerow(['path','seconds','sample_peak_dBFS','measured_LUFS','true_peak_dBTP','leading_silence_seconds','trailing_silence_seconds','loop_sample_delta']);w.writerows(rows)
print('Decoded',len(rows),'files; see MasteringQA.csv')
