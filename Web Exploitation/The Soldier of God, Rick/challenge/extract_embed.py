import sys
import struct
import os
from elftools.elf.elffile import ELFFile
from elftools.elf.sections import SymbolTableSection

def vaddr_to_offset(elf, vaddr):
    """Translates a Virtual Address to a physical File Offset using ELF segments."""
    for segment in elf.iter_segments():
        if segment['p_type'] == 'PT_LOAD':
            start = segment['p_vaddr']
            end = start + segment['p_memsz']
            if start <= vaddr < end:
                return (vaddr - start) + segment['p_offset']
    raise ValueError(f"Address {hex(vaddr)} not found in any LOAD segment.")

def read_go_string(elf_stream, elf_obj, ptr, length):
    """Reads a Go string (ptr + len) from the binary."""
    if length == 0:
        return b""
    
    try:
        offset = vaddr_to_offset(elf_obj, ptr)
        elf_stream.seek(offset)
        return elf_stream.read(length)
    except ValueError:
        return b"<invalid_ptr>"

def find_embed_symbol(elf):
    """
    Scans the ELF symbol table for likely embed.FS variables.
    Heuristic: STT_OBJECT type + Size 8 (pointer) + Common naming patterns.
    """
    symbol_table = elf.get_section_by_name('.symtab')
    if not symbol_table:
        print("[-] No symbol table found (binary is stripped). Auto-detection failed.")
        return None

    candidates = []
    
    # Common keywords developers use for embed variables
    keywords = ['embed', 'assets', 'static', 'content', 'fs', 'files']
    
    for sym in symbol_table.iter_symbols():
        # strict check: must be an OBJECT (variable) and size 8 (sizeof(embed.FS))
        if sym['st_info']['type'] == 'STT_OBJECT' and sym['st_size'] == 8:
            name = sym.name.lower()
            # Filter out internal Go runtime variables
            if 'runtime.' in name or 'type.' in name or 'go.' in name:
                continue
                
            if any(k in name for k in keywords):
                candidates.append(sym)

    if not candidates:
        return None
    
    # If multiple found, prefer the one with "embed" in the name, or return the first
    print(f"[*] Found {len(candidates)} candidate symbols:")
    for c in candidates:
        print(f"    - {c.name} @ {hex(c['st_value'])}")
        
    best_candidate = candidates[0]
    print(f"[*] Auto-selecting: {best_candidate.name} @ {hex(best_candidate['st_value'])}")
    return best_candidate['st_value']

def main():
    if len(sys.argv) < 2:
        print("Usage: python3 extract_embed.py <binary_path> [optional_hex_addr]")
        sys.exit(1)

    binary_path = sys.argv[1]
    
    with open(binary_path, 'rb') as f:
        elf = ELFFile(f)

        # --- Auto-Detection Logic ---
        if len(sys.argv) >= 3:
            fs_vaddr = int(sys.argv[2], 16)
        else:
            print("[*] No address provided. Attempting to find embed.FS automatically...")
            fs_vaddr = find_embed_symbol(elf)
            if fs_vaddr is None:
                print("[-] Could not auto-detect address. Please find it manually with 'nm' or Ghidra.")
                sys.exit(1)

        # --- Step 1: Locate the []file slice header ---
        try:
            fs_offset = vaddr_to_offset(elf, fs_vaddr)
        except ValueError as e:
            print(f"[-] Error: {e}")
            print("[-] The detected address might be virtual (PIE). Check binary base.")
            sys.exit(1)

        f.seek(fs_offset)
        
        # Read the pointer to the slice header
        slice_header_vaddr = struct.unpack('<Q', f.read(8))[0]
        print(f"[+] Found pointer to slice header at: {hex(slice_header_vaddr)}")

        if slice_header_vaddr == 0:
            print("[-] Pointer is NULL. This might not be the correct embed struct.")
            sys.exit(1)

        # --- Step 2: Read the Slice Header ---
        try:
            slice_header_offset = vaddr_to_offset(elf, slice_header_vaddr)
        except ValueError:
            print("[-] Slice header points to invalid memory. Wrong address?")
            sys.exit(1)

        f.seek(slice_header_offset)
        
        files_array_vaddr = struct.unpack('<Q', f.read(8))[0]
        files_count = struct.unpack('<Q', f.read(8))[0]
        
        print(f"[+] Found files array at: {hex(files_array_vaddr)}")
        print(f"[+] Found {files_count} files in the embed system.")
        
        if files_count > 10000:
            print("[-] Suspiciously high file count. Extraction aborted (likely wrong address).")
            sys.exit(1)

        # --- Step 3: Iterate over the files array ---
        FILE_STRUCT_SIZE = 48
        output_dir = "extracted_embed"
        os.makedirs(output_dir, exist_ok=True)

        current_file_vaddr = files_array_vaddr

        for i in range(files_count):
            try:
                file_offset = vaddr_to_offset(elf, current_file_vaddr)
            except ValueError:
                print(f"[-] Error reading file struct #{i}. Stopping.")
                break

            f.seek(file_offset)
            
            # Read Name String Header
            name_ptr = struct.unpack('<Q', f.read(8))[0]
            name_len = struct.unpack('<Q', f.read(8))[0]
            
            # Read Data String Header
            data_ptr = struct.unpack('<Q', f.read(8))[0]
            data_len = struct.unpack('<Q', f.read(8))[0]
            
            # Fetch actual content
            file_name_bytes = read_go_string(f, elf, name_ptr, name_len)
            file_data = read_go_string(f, elf, data_ptr, data_len)
            
            file_name = file_name_bytes.decode('utf-8', errors='ignore')
            
            # Safety check for empty names or weird chars
            if not file_name:
                file_name = f"unknown_{i}"

            # Handle subdirectories in names (e.g., "static/style.css")
            # Remove ".." to prevent directory traversal
            clean_name = file_name.replace('..', '')
            if clean_name.startswith('/'): clean_name = clean_name[1:]

            full_path = os.path.join(output_dir, clean_name)
            os.makedirs(os.path.dirname(full_path), exist_ok=True)
            
            print(f"    [-] Extracting: {file_name} ({data_len} bytes)")
            
            # Write to disk
            if not os.path.isdir(full_path) and data_len > 0:
                 with open(full_path, 'wb') as out_f:
                    out_f.write(file_data)

            # Move to next struct
            current_file_vaddr += FILE_STRUCT_SIZE

        print(f"\n[+] Extraction complete. Check folder: {output_dir}")

if __name__ == "__main__":
    main()
