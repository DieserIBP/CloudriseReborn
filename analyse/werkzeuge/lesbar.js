// node lesbar.js <listing.luac.txt> [function name or #n, regex] [from line] [to line]
// Folds a listing of skripte-export.js into short, readable lines: registers are replaced by what was put into them.
// Only a reading aid. "if X else->17" runs the next lines when X holds and jumps to :17 otherwise. In doubt the listing counts.
const fs = require('fs'), [, , file, want, from, to] = process.argv;
const L = fs.readFileSync(file, 'utf8').split(/\r?\n/), fns = [], stack = [];
L.forEach((l, i) => {
  let m;
  if ((m = l.match(/^(\s*)function (.*) -- L/))) { fns.push({ d: m[1].length / 2, head: m[2], line: i + 1, code: [], end: i + 1 }); stack[m[1].length] = fns.at(-1); }
  else if ((m = l.match(/^(\s*)( [ \d]\d|\d{3,}|  \d) (.*)$/)) || (m = l.match(/^(\s+?)(\d+) (.*)$/))) { const f = fns.at(-1); if (f) { f.code[+m[2]] = m[3]; f.end = i + 1; } }
});
const short = s => /^[\w."\[\]:]+$/.test(s) || s.length < 90;
function fold(f) {
  const out = [], c = f.code, target = new Set();
  c.forEach(l => { const m = l.match(/(?:goto|->) (\d+)/); if (m) target.add(+m[1]); });
  c.forEach((l, i) => { if (/^R\d+ = (true|false) ; skip/.test(l)) target.add(i + 2); });
  let r = {}, dirty = new Set(), tmp = 0;
  const p = () => '  '.repeat(f.d + 1), say = s => out.push(p() + s);
  const g = n => r[n] ?? n, set = (n, e) => { r[n] = e; dirty.add(n); };
  const flush = () => { for (const n of dirty) if (r[n] !== undefined && r[n] !== n) say(`${n} = ${r[n]}`); r = {}; dirty = new Set(); };
  const sub = s => s.replace(/"(?:[^"\\]|\\.)*"|(?<![\w:"])R\d+(?!\d)/g, x => x[0] === '"' ? x : g(x));
  const spill = () => { for (const n in r) if (/\(|\{|up:|\[|\./.test(r[n]) && dirty.has(n) && !/^closure|^"/.test(r[n]) && !/^t\d+$/.test(r[n])) { } };
  const dot = s => s.replace(/_ENV\["(\w+)"\]/g, '$1').replace(/\["([A-Za-z_]\w*)"\]/g, '.$1');
  for (let i = 1; i < c.length; i++) {
    let l = c[i], m; if (l === undefined) continue;
    if (target.has(i)) { flush(); out.push('  '.repeat(f.d) + `:${i}`); }
    if (/^OP53/.test(l)) continue;
    if ((m = l.match(/^OP(?:49|50) A(\d+) R(\d+) ("(?:[^"\\]|\\.)*"|\S+)/))) set('R' + m[1], m[2] === '0' ? (/^"/.test(m[3]) ? m[3].slice(1, -1) : `_ENV[${g(m[3])}]`) : `up${m[2]}[${g(m[3])}]`);
    else if ((m = l.match(/^(ADD|SUB|MUL|DIV|MOD|IDIV|POW|BAND|BOR|BXOR|SHL|SHR) A(\d+) (\S+) (\S+) \[/))) set('R' + m[2], `(${g(m[3])} ${{ ADD: '+', SUB: '-', MUL: '*', DIV: '/', MOD: '%', IDIV: '//', POW: '^', BAND: '&', BOR: '|', BXOR: '~', SHL: '<<', SHR: '>>' }[m[1]]} ${g(m[4])})`);
    else if ((m = l.match(/^UNM A(\d+) (\S+)/))) set('R' + m[1], '-' + g(m[2]));
    else if ((m = l.match(/^(R\d+) = (R\d+); (R\d+) = \2:\[(.+)\]$/))) { const o = g(m[2]); set(m[1], '@self'); set(m[3], `${o}:${m[4].replace(/"/g, '')}`); }
    else if ((m = l.match(/^(R\d+) = (true|false) ; skip/))) { say(`${m[1]} = ${m[2]}; goto ${i + 2}`); delete r[m[1]]; dirty.delete(m[1]); }
    else if ((m = l.match(/^R(\d+)\.\.R(\d+) = nil$/))) for (let k = +m[1]; k <= +m[2]; k++) set('R' + k, 'nil');
    else if ((m = l.match(/^R(\d+) = concat R(\d+)\.\.R(\d+)/))) { const a = []; for (let k = +m[2]; k <= +m[3]; k++) a.push(g('R' + k)); set('R' + m[1], a.join('..')); }
    else if ((m = l.match(/^(?:(R\d+)(?:\.\.(R\d+)|(\.\.))? = )?(return )?(R\d+)\((.*)\)$/))) {
      let a = m[6].split(', ').filter(Boolean).map(x => /\.\.$/.test(x) ? (() => { const b = +x.slice(1, -2), z = []; for (let k = b; k < b + 20; k++) { const e = r['R' + k]; if (e === undefined) break; z.push(e); if (e.startsWith('*')) break; } return z.join(', '); })() : g(x)).filter(x => x !== '@self');
      const e = dot(`${g(m[5])}(${a.join(', ')})`);
      if (m[4]) { say('return ' + e); i++; if (target.has(i)) i--; continue; }
      if (!m[1]) say(e);
      else if (m[3]) { r[m[1]] = '*' + e; dirty.add(m[1]); }
      else if (m[2]) { const n = []; for (let k = +m[1].slice(1); k <= +m[2].slice(1); k++) { n.push(`t${++tmp}`); set('R' + k, `t${tmp}`); } say(`${n.join(', ')} = ${e}`); }
      else if (/^R\d+ = /.test('') || /GetProperty|_L\(|tostring|tonumber|type\(|GetLocalPlayer|math\.|GetTable/.test(e) && short(e)) set(m[1], e);
      else { say(`t${++tmp} = ${e}`); set(m[1], `t${tmp}`); }
    }
    else if ((m = l.match(/^(R\d+) = \{\}/))) { say(`t${++tmp} = {}`); set(m[1], `t${tmp}`); }
    else if ((m = l.match(/^if (.*) skip else (R\d+)=(R\d+)$/))) { flush(); say(`if ${dot(sub(m[1]))} skip else ${m[2]} = ${m[3]}`); }
    else if ((m = l.match(/^if (.*?)(?: then)? skip$/))) {
      const cond = dot(sub(m[1])), g2 = c[i + 1]?.match(/^goto (\d+)/), keep = { ...r }, kd = new Set(dirty); flush();
      if (g2 && !target.has(i + 1)) { say(`if ${cond}  else->${g2[1]}`); i++; } else say(`if ${cond} skip`);
      r = {}; for (const n in keep) if (/^(t\d+|"[^"]*"|-?[\d.]+|nil|true|false)$/.test(keep[n])) r[n] = keep[n];
    }
    else if (/^(goto|forloop|forprep|tforloop)/.test(l)) { const s = sub(l.replace(/^(for\w+|tforloop) (R\d+)/, '$1 $2')); if (/^forprep/.test(l)) { const b = +l.match(/R(\d+)/)[1]; say(`for R${b + 3} = ${g('R' + b)}, ${g('R' + (b + 1))} step ${g('R' + (b + 2))}`); for (let k = b; k < b + 3; k++) { delete r['R' + k]; dirty.delete('R' + k); } } flush(); say(/^goto/.test(l) ? l : l); r = {}; }
    else if (/ = iter /.test(l)) { flush(); say(dot(l)); }
    else if (/^return/.test(l)) { say(dot(sub(l))); r = {}; dirty = new Set(); }
    else if (/^setlist R(\d+) n=(\d+)/.test(l)) { const [, b, n] = l.match(/^setlist R(\d+) n=(\d+)/); const a = []; for (let k = 1; k <= (+n || 30); k++) { const e = r['R' + (+b + k)]; if (e === undefined) break; a.push(e); } say(dot(`${g('R' + b)} << ${a.join(', ')}`)); }
    else if ((m = l.match(/^(R\d+) = (.*)$/))) { const e = dot(sub(m[2])); if (e.length > 160) { say(`t${++tmp} = ${e}`); set(m[1], `t${tmp}`); } else set(m[1], e); }
    else if ((m = l.match(/^(.*?) = (.*)$/))) { say(dot(sub(m[1])) + ' = ' + dot(sub(m[2]))); }
    else say(l);
  }
  return out;
}
for (const f of fns) {
  if (want && want !== '.' && !new RegExp(want).test(f.head)) continue;
  if (from && (f.end < +from || f.line > +(to || 1e9))) continue;
  console.log('  '.repeat(f.d) + `function ${f.head.replace(/"/g, '')}  -- line ${f.line}`); for (const x of fold(f)) console.log(x);
}
