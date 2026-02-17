import builtins
builtins.input=lambda p='':'A'
import chall_pkg
import c2cext
import time

start=time.time()

alph=list(b'0123456789abcdef')
BLK=chall_pkg.x1II11I1I11II11111IIIIII1
KLEN=chall_pkg.x11III11II1111I1111I11I1I
const=chall_pkg.xIII11II1I1III1111111II1I

co=chall_pkg.main.__code__.co_consts
enc_pt=co[5]
check_ct=co[6]
pt=chall_pkg.BB().d(enc_pt)
if len(pt)%BLK:
    pt=pt + b'\x00'*(BLK-(len(pt)%BLK))
blocks=[pt[i:i+BLK] for i in range(0,len(pt),BLK)]
print('blocks',len(blocks),'chunks',len(check_ct), flush=True)

DEPS=[]
for i in range(BLK):
    DEPS.append((i, 8+(i&3), (i+1)&7, 8+((i+1)&3)))

base=bytearray(b'0'*KLEN)
pre=[]
for i in range(BLK):
    t0=time.time()
    d0,d1,d2,d3=DEPS[i]
    m={}
    for a in alph:
        for b in alph:
            for c in alph:
                for d in alph:
                    k=bytearray(base)
                    k[d0]=a; k[d1]=b; k[d2]=c; k[d3]=d
                    kb=bytes(k)
                    o0=chall_pkg.f2(blocks[0], kb)[i]
                    o1=chall_pkg.f2(blocks[1], kb)[i]
                    o2=chall_pkg.f2(blocks[2], kb)[i]
                    sig=(o0<<16)|(o1<<8)|o2
                    lst=m.get(sig)
                    if lst is None:
                        m[sig]=[(a,b,c,d)]
                    else:
                        lst.append((a,b,c,d))
    pre.append(m)
    print('pre i',i,'keys',len(m),'dt',round(time.time()-t0,2), flush=True)
print('precomputed all in',round(time.time()-start,2), 's', flush=True)

keys=[]
for idx,ct in enumerate(check_ct):
    cand_by_i=[]
    for i in range(BLK):
        sig=(ct[i]<<16)|(ct[BLK+i]<<8)|ct[2*BLK+i]
        cands=pre[i].get(sig,[])
        if not cands:
            raise SystemExit('no candidates chunk %d i %d' % (idx, i))
        # if collision, verify with extra blocks
        if len(cands)>1:
            valid=[]
            d0,d1,d2,d3=DEPS[i]
            for a,b,c,d in cands:
                k=bytearray(base)
                k[d0]=a; k[d1]=b; k[d2]=c; k[d3]=d
                kb=bytes(k)
                ok=True
                off=3*BLK
                for bi in range(3, len(blocks)):
                    if chall_pkg.f2(blocks[bi], kb)[i] != ct[off+i]:
                        ok=False
                        break
                    off += BLK
                if ok:
                    valid.append((a,b,c,d))
            cands=valid
            if not cands:
                raise SystemExit('postverify none chunk %d i %d' % (idx,i))
        cand_by_i.append(cands)

    order=list(range(BLK))
    order.sort(key=lambda i: len(cand_by_i[i]))
    sol=[None]

    def bt(pos, asg):
        if sol[0] is not None:
            return
        if pos==len(order):
            k=[0]*KLEN
            for j in range(8):
                v=asg.get(('A',j))
                if v is None: return
                k[j]=v
            for j in range(4):
                v=asg.get(('B',j))
                if v is None: return
                k[8+j]=v
            kb=bytes(k)
            if chall_pkg.f3(pt, kb) == ct:
                sol[0]=kb
            return
        i=order[pos]
        for a,b,c,d in cand_by_i[i]:
            updates=[]
            ok=True
            req=[(('A',i),a), (('B',i&3),b), (('A',(i+1)&7),c), (('B',(i+1)&3),d)]
            for key,val in req:
                cur=asg.get(key)
                if cur is None:
                    asg[key]=val
                    updates.append(key)
                elif cur!=val:
                    ok=False
                    break
            if ok:
                bt(pos+1, asg)
            for key in updates:
                del asg[key]
            if sol[0] is not None:
                return

    bt(0,{})
    if sol[0] is None:
        raise SystemExit('no key for chunk %d' % idx)
    keys.append(sol[0])
    print('chunk',idx+1,'key',sol[0].decode(), flush=True)

hex_stream=b''.join(keys)
print('hex stream len',len(hex_stream), flush=True)

x_padded=bytes.fromhex(hex_stream.decode())
print('x_padded len',len(x_padded), flush=True)

x2=c2cext.x00OOO000OOOO00OOO000OO0O()
x3=c2cext.x000O000000O00O0O000OO00O()

def tb(n):
    return n.to_bytes((n.bit_length()+7)//8 or 1,'big')

p=int.from_bytes(c2cext.xOOO0O0000O0O0O0O0OO00O0O(tb(x2)),'big')
q=int.from_bytes(c2cext.xOOO0O0000O0O0O0O0OO00O0O(tb(x3)),'big')
n=p*q
phi=(p-1)*(q-1)
d=pow(65537,-1,phi)

found=False
for pad in range(0,12):
    if pad and x_padded[-pad:] != (b'X'*pad):
        continue
    x = x_padded[:-pad] if pad else x_padded
    y = int.from_bytes(x,'big')
    m = pow(y,d,n)
    xb = m.to_bytes((m.bit_length()+7)//8 or 1,'big')
    inp = bytes((xb[i] ^ const[i % len(const)]) for i in range(len(xb)))
    try:
        s=inp.decode()
    except Exception:
        s=None
    print('pad',pad,'len',len(inp),'repr',repr(inp[:32]), flush=True)
    if s and s.startswith('C2C{') and s.endswith('}'):
        print('FLAG',s, flush=True)
        found=True
        break

if not found:
    print('no flag found', flush=True)
print('done in',round(time.time()-start,2),'s', flush=True)
