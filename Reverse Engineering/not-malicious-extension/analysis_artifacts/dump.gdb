set pagination off
set breakpoint pending on
set follow-fork-mode child
set detach-on-fork on
python
import gdb
count = 0
class BP(gdb.Breakpoint):
    def stop(self):
        global count
        try:
            s = int(gdb.parse_and_eval('$rdi'))
            ln = int(gdb.parse_and_eval('$rsi'))
            if ln > 64:
                fname = f"/tmp/pybytes_{count}_{ln}.bin"
                gdb.execute(f"dump binary memory {fname} {s} {s+ln}")
                count += 1
        except Exception:
            pass
        return False
BP('PyBytes_FromStringAndSize')
end
run < /tmp/inp.txt
