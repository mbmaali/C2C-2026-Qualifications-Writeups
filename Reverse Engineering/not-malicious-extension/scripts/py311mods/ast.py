# minimal shim for this challenge runtime

def literal_eval(s):
    # challenge payload only uses Python literals (bytes tuple/string/int)
    return eval(s, {'__builtins__': {}}, {})
