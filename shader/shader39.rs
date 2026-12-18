// SPDX-License-Identifier: GPL-3.0-or-later
// Offline, single-program translator for Vodka RDNA v1.4.2-pre.3.
use larp_shader::emit;
use std::fs::{File, OpenOptions};
use std::io::{BufReader, Read, Write};
use std::path::Path;
use std::process::ExitCode;

const INPUT: &str = "39f0e9aeb156a61c22b50533c2ddd2dc3267b1a7a5f9c307e94b5d6bcb799c43";
const OUTPUT: &str = "d00877490401cc9ad7d43502fa15c243a93f3cd71f89d82c0a1a7fce915f2433";

fn find(mut r: impl Read) -> Result<Vec<u8>, u8> {
    let mut tag = [0; 8];
    r.read_exact(&mut tag).map_err(|_| 11u8)?;
    if &tag != b"VICPSHD1" { return Err(11); }
    let mut buf = Vec::new();
    loop {
        let mut size = [0; 4];
        if r.read(&mut size[..1]).map_err(|_| 11u8)? == 0 { return Err(12); }
        r.read_exact(&mut size[1..]).map_err(|_| 11u8)?;
        let n = u32::from_le_bytes(size) as usize;
        if !(32..=32*1024*1024).contains(&n) { return Err(11); }
        buf.resize(n,0);
        r.read_exact(&mut buf).map_err(|_| 11u8)?;
        if blake3::hash(&buf).to_hex().as_str() == INPUT { return Ok(buf); }
    }
}

fn generate(cache: &Path, out: &Path) -> Result<(), u8> {
    let container = find(BufReader::new(File::open(cache).map_err(|_|10u8)?))?;
    emit::set_host_amd(true);
    emit::set_host_max_wave(64);
    let mut dxil = emit::translate(&container).map_err(|_|13u8)?.dxil;
    if dxil.len()!=77796 || &dxil[..4]!=b"DXBC" { return Err(13); }
    let digest=emit::container_digest(&dxil);
    dxil[4..20].copy_from_slice(&digest);
    if blake3::hash(&dxil).to_hex().as_str()!=OUTPUT { return Err(13); }
    let mut f=OpenOptions::new().write(true).create_new(true).open(out).map_err(|_|14u8)?;
    f.write_all(&dxil).and_then(|_|f.sync_all()).map_err(|_|14u8)
}

fn main() -> ExitCode {
    let args: Vec<_> = std::env::args_os().collect();
    if args.len()!=3 { return ExitCode::from(2); }
    match generate(Path::new(&args[1]),Path::new(&args[2])) {
        Ok(()) => ExitCode::SUCCESS,
        Err(code) => ExitCode::from(code)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test] fn rejects_other_inputs() {
        for bad in [&b"notacache"[..], b"VICPSHD1\x00", b"VICPSHD1\xff\xff\xff\xff", b"VICPSHD1\x20\0\0\0test"] {
            assert_eq!(find(bad),Err(11));
        }
        let mut sample=b"VICPSHD1\x20\0\0\0".to_vec();
        sample.extend([0;32]);
        assert_eq!(find(&sample[..]),Err(12));
        assert_eq!(find(&b"VICPSHD1"[..]),Err(12));
    }
}
