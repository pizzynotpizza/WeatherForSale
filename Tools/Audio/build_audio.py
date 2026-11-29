"""Reproducible audio mastering. Originals are never overwritten."""
from pathlib import Path
import subprocess, json, csv, wave, re, concurrent.futures, shutil
import numpy as np
ROOT=Path(__file__).resolve().parents[2]
ST=ROOT/'_audio_staging'; OUT=ROOT/'Assets/Audio'; ST.mkdir(exist_ok=True)
for filename in ['hero_menu.ogg','hero_gameplay.ogg']:
 if not (ST/filename).exists(): shutil.copy2(ROOT/'Sound/AudioSources'/filename, ST/filename)
for d in ['SFX','BGM','Ambience']: (OUT/d).mkdir(parents=True,exist_ok=True)
def run(args):
 r=subprocess.run(args,capture_output=True,text=True)
 if r.returncode: raise RuntimeError(r.stderr[-1800:])
 return r.stdout,r.stderr
def probe(p):
 try:
  j=json.loads(run(['ffprobe','-v','error','-show_format','-show_streams','-of','json',str(p)])[0]); s=j['streams'][0]
  return [str(p.relative_to(ROOT)),j['format'].get('duration'),s.get('sample_rate'),s.get('channels'),'decoded metadata']
 except Exception as e:return [str(p.relative_to(ROOT)),0,0,0,str(e)[:160]]
files=[p for base in ['Assets','Sound'] for p in (ROOT/base).rglob('*') if p.suffix.lower() in ['.wav','.ogg','.mp3','.aif','.aiff','.flac']]
with (OUT/'OriginalAudioAudit.csv').open('w',newline='',encoding='utf-8') as f:
 w=csv.writer(f);w.writerow(['path','seconds','sample_rate','channels','status'])
 with concurrent.futures.ThreadPoolExecutor(max_workers=8) as pool:w.writerows(pool.map(probe,files))
rate=44100; rng=np.random.default_rng(731)
def write(name,x):
 if x.ndim==1:x=np.column_stack([x,x])
 x=x/max(1,np.max(np.abs(x))/0.8)
 p=ST/(name+'.wav')
 with wave.open(str(p),'wb') as w:w.setparams((2,2,rate,0,'NONE',''));w.writeframes((x*32767).astype('<i2').tobytes())
 return p
def tone(name,f=660,d=.35,fall=9,up=0):
 t=np.arange(int(rate*d))/rate
 x=(np.sin(2*np.pi*(f*t+up*t*t))+.2*np.sin(2*np.pi*2*f*t))*np.exp(-fall*t)*np.minimum(t/.004,1)
 x*=np.minimum((d-t)/.015,1)
 if name in ['UiClick','Confirm','Sale','Upgrade']:
  l=x.copy();r=x.copy()
  for delay,g in [(.053,.18),(.113,.08)]:
   n=int(delay*rate);l[n:]+=g*x[:-n];n+=337;r[n:]+=g*x[:-n]
  x=np.column_stack([l,r])
 return write(name,x)
def noise(name,d=12,color=100,wind=True):
 n=int(rate*d); freqs=np.fft.rfftfreq(n,1/rate); phase=rng.uniform(0,2*np.pi,len(freqs))
 amp=1/np.maximum(freqs,color)**(.9 if wind else .35);amp[freqs<35]=0;amp[freqs>6500]=0
 x=np.fft.irfft(amp*np.exp(1j*phase),n=n);x/=np.max(np.abs(x))
 t=np.arange(n)/rate;x*=.55+.2*np.cos(2*np.pi*t/d)+.1*np.cos(6*np.pi*t/d)
 if name=='Suction':x+=.1*np.sin(2*np.pi*140*t)+.05*np.sin(2*np.pi*280*t)
 return write(name,x)
mapping={}; credits=[]
def master(key,src,kind,author='Procedural synthesis by Codex',license='Original generated audio',url='Tools/Audio/build_audio.py'):
 prefix={'SFX':'sfx_tech_','BGM':'bgm_','Ambience':'amb_'}[kind]
 filename=prefix+re.sub(r'(?<!^)(?=[A-Z])','_',key).lower()+('_01.wav' if kind=='SFX' else '_loop.ogg')
 dest=OUT/kind/filename; target={'SFX':-14,'BGM':-16,'Ambience':-20}[kind]
 af=''
 if kind=='SFX':af='silenceremove=start_periods=1:start_silence=0.003:start_threshold=-50dB,areverse,silenceremove=start_periods=1:start_silence=0.003:start_threshold=-50dB,areverse,'
 af+=f'loudnorm=I={target}:TP=-1.5:LRA=11'
 if kind=='Ambience':af+=',afade=t=in:st=0:d=1.5'
 args=['ffmpeg','-y','-v','error','-i',str(src),'-af',af,'-ar','44100']
 args+=['-c:a','pcm_s16le'] if kind=='SFX' else ['-c:a','libvorbis','-q:a','5']
 run(args+[str(dest)])
 mapping[key]=str(dest.relative_to(ROOT)).replace('\\','/')
 credits.append([key,mapping[key],author,license,url,target,kind,'Trim + loudness normalization' if kind=='SFX' else 'Loudness normalization'])
 print(key,flush=True)
tech={'UiClick':(1320,.5,13,0),'Confirm':(880,.45,9,280),'Error':(240,.25,10,-180),'Dialog':(520,.07,55,800),'Voice':(440,.09,40,900),'Skip':(600,.16,20,900),'Jump':(260,.24,9,1100),'PauseOpen':(700,.28,12,300),'Checkpoint':(990,.4,8,250),'WeatherCollect':(540,.25,12,600),'SuckPress':(420,.12,20,900),'SuckDone':(1050,.7,6,160),'Shard':(1600,.4,12,300),'Achievement':(880,.6,7,500),'Sale':(1100,.5,8,350),'Upgrade':(600,.8,5,1100),'Warning':(880,.18,12,0),'MapOpen':(480,.3,9,750),'MapClose':(700,.22,12,-800),'CustomerArrive':(1300,.7,6,0),'PageTurn':(650,.16,15,350)}
for key,params in tech.items():master(key,tone(key,*params),'SFX')
kenney=ROOT/'Sound/Sound Effect'
sources={'Bounce':('kenney_impact-sounds','impactSoft_medium_000.ogg'),'Hit':('kenney_impact-sounds','impactPunch_medium_000.ogg'),'BossHurt':('kenney_sci-fi-sounds','impactMetal_000.ogg'),'BossCharge':('kenney_sci-fi-sounds','lowFrequency_explosion_000.ogg'),'BossHail':('kenney_sci-fi-sounds','laserSmall_000.ogg'),'BossRoar':('kenney_sci-fi-sounds','spaceEngineLarge_000.ogg'),'BossWind':('kenney_sci-fi-sounds','thrusterFire_000.ogg'),'Thunder':('kenney_sci-fi-sounds','lowFrequency_explosion_001.ogg')}
for i in range(4):sources['Step'+str(i)]=('kenney_impact-sounds',f'footstep_grass_00{i}.ogg')
for key,(pack,name) in sources.items():
 src=kenney/pack/'Audio'/name
 master(key,src,'SFX','Kenney','CC0','https://kenney.nl/assets/'+pack.removeprefix('kenney_'))
for key,freqs in [('Victory',[392,494,587,784]),('Ending',[392,494,587,784]),('GameOver',[392,330,262])]:
 t=np.arange(rate*3)/rate;x=np.zeros(len(t))
 for i,f in enumerate(freqs):
  u=t-i*.19;env=np.where(u>=0,np.minimum(np.maximum(u,0)/.025,1)*np.exp(-np.maximum(u,0)*2.6),0)
  # Brass-like additive fanfare, original notes and voicing.
  x+=env*sum(np.sin(2*np.pi*f*h*u)/h**1.35 for h in range(1,9))*.25
 master(key,write(key,x),'SFX')
for key in ['Wind','DesertWind','Blizzard','Rain','Glide','Suction']:
 master(key,noise(key,color=250 if key=='Blizzard' else 80,wind=key!='Rain'),'Ambience')
master('Adventure',ST/'hero_menu.ogg','BGM','Brandon Morris (HaelDB)','CC0','https://opengameart.org/content/orchestra-loop')
master('Action',ST/'hero_gameplay.ogg','BGM','migfus20; seamless loop edit by qubodup','CC-BY 4.0','https://opengameart.org/content/hero-on-guard-orchestra-loop-edit')
for alias in ['ForestTheme','DesertTheme','GlacierTheme','ValleyTheme','Tempest']:mapping[alias]=mapping['Action']
for alias in ['ShopTheme','CutsceneTheme']:mapping[alias]=mapping['Adventure']
(OUT/'catalog.json').write_text(json.dumps(mapping,indent=2),encoding='utf-8')
with (OUT/'Manifest.csv').open('w',newline='',encoding='utf-8') as f:
 w=csv.writer(f);w.writerow(['key','path','author','license','source','target_LUFS','category','processing']);w.writerows(credits)
lines=['# Audio credits','','Original generated clips are procedural waveforms made for this project; no external samples or Marvel melodies were used.','Music and Kenney clips retain the licenses below. Modified files were normalized; SFX were silence-trimmed.','','CC0: https://creativecommons.org/publicdomain/zero/1.0/','CC-BY 4.0: https://creativecommons.org/licenses/by/4.0/','','| File | Creator | License | Source |','|---|---|---|---|']
lines += [f'| {p} | {a} | {l} | {u} |' for k,p,a,l,u,_,_,_ in credits]
(OUT/'CREDITS.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
