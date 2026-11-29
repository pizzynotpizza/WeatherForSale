from pathlib import Path
import subprocess,json,re,wave,numpy as np,csv
root=Path(__file__).resolve().parents[2]; st=root/'_audio_staging'; out=root/'Assets/Audio'
def ff(args):
 r=subprocess.run(['ffmpeg','-y','-hide_banner']+args,capture_output=True,text=True)
 if r.returncode:raise RuntimeError(r.stderr[-2000:])
 return r.stderr
for source,key in [('hero_menu.ogg','adventure'),('hero_gameplay.ogg','action')]:
 src=st/source
 log=ff(['-i',str(src),'-af','loudnorm=I=-16:TP=-2.5:LRA=11:print_format=json','-f','null','-'])
 m=json.loads(re.search(r'\{\s*"input_i".*?\}',log,re.S).group())
 filt='loudnorm=I=-16:TP=-2.5:LRA=11:linear=true:'+':'.join(k+'='+m[v] for k,v in [('measured_I','input_i'),('measured_TP','input_tp'),('measured_LRA','input_lra'),('measured_thresh','input_thresh'),('offset','target_offset')])
 ff(['-i',str(src),'-af',filt,'-ar','44100','-c:a','libvorbis','-q:a','5',str(out/'BGM'/f'bgm_{key}_loop.ogg')])
 print('Mastered',key,flush=True)
# Preserve original generated periodic wind at the loop boundary; fade at playback startup.
for p in (out/'Ambience').glob('*.ogg'):
 key=next(k for k,v in json.loads((out/'catalog.json').read_text()).items() if Path(v).name==p.name)
 src=st/(key+'.wav')
 ff(['-i',str(src),'-af','loudnorm=I=-20:TP=-2.5:LRA=11','-ar','44100','-c:a','libvorbis','-q:a','5',str(p)])
t=np.arange(22050)/44100
x=.35*np.sin(2*np.pi*(1800*t+700*t*t+30*np.sin(t*32)))*np.sin(np.pi*t/.5)**2
p=st/'Bird.wav'
with wave.open(str(p),'wb') as w:w.setparams((1,2,44100,0,'NONE',''));w.writeframes((x*32767).astype('<i2').tobytes())
dest=out/'SFX/sfx_nature_bird_01.wav'
ff(['-i',str(p),'-af','loudnorm=I=-14:TP=-1.5:LRA=11','-ar','44100','-c:a','pcm_s16le',str(dest)])
cat=json.loads((out/'catalog.json').read_text());cat['Bird']='Assets/Audio/SFX/sfx_nature_bird_01.wav';(out/'catalog.json').write_text(json.dumps(cat,indent=2))
with (out/'CREDITS.md').open('a',encoding='utf-8') as f:f.write('| Assets/Audio/SFX/sfx_nature_bird_01.wav | Procedural synthesis by Codex | Original generated audio | Tools/Audio/finalize_audio.py |\n')
with (out/'Manifest.csv').open('a',newline='',encoding='utf-8') as f:csv.writer(f).writerow(['Bird',cat['Bird'],'Procedural synthesis by Codex','Original generated audio','Tools/Audio/finalize_audio.py',-14,'SFX','Loudness normalization'])
# Reconstruction peak measured at -1.23 dBTP after the first mastering pass.
wind=out/'SFX/sfx_tech_boss_wind_01.wav'
ff(['-i',str(wind),'-af','volume=-0.4dB','-ar','44100','-c:a','pcm_s16le',str(st/'bosswind_fixed.wav')])
import shutil
shutil.copy2(st/'bosswind_fixed.wav',wind)
