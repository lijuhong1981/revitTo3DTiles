'use strict';
// Minimal local static server for the Cesium test viewer.
// Serves: viewer HTML (/), repo output (/output), local Cesium build (/cesium).
const http = require('http');
const fs = require('fs');
const path = require('path');

const VIEWER = __dirname;
const REPO = path.resolve(__dirname, '..', '..');
const OUTPUT = process.env.OUTPUT_DIR || path.join(REPO, 'output');
const CESIUM = process.env.CESIUM_DIR ||
  path.resolve(REPO, '..', 'modelTo3DTiles', 'node_modules', 'cesium', 'Build', 'Cesium');

const MIME = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'application/javascript; charset=utf-8',
  '.mjs': 'application/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.json': 'application/json; charset=utf-8',
  '.b3dm': 'application/octet-stream',
  '.glb': 'model/gltf-binary',
  '.gltf': 'model/gltf+json',
  '.bin': 'application/octet-stream',
  '.wasm': 'application/wasm',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.jpeg': 'image/jpeg',
  '.gif': 'image/gif',
  '.svg': 'image/svg+xml',
  '.webp': 'image/webp',
  '.ktx2': 'image/ktx2',
  '.xml': 'application/xml',
  '.txt': 'text/plain; charset=utf-8',
};

function sendText(res, status, text) {
  res.writeHead(status, { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' });
  res.end(text);
}

function resolveUnder(root, rel) {
  const full = path.resolve(root, rel.replace(/^[\\/]+/, ''));
  const base = path.resolve(root);
  if (full !== base && !full.startsWith(base + path.sep)) return null;
  return full;
}

function serveFile(res, file) {
  if (!file) return sendText(res, 403, 'Forbidden');
  fs.stat(file, (err, st) => {
    if (err || !st.isFile()) return sendText(res, 404, 'Not found: ' + file);
    res.writeHead(200, {
      'Content-Type': MIME[path.extname(file).toLowerCase()] || 'application/octet-stream',
      'Content-Length': st.size,
      'Cache-Control': 'no-store',
    });
    fs.createReadStream(file).pipe(res);
  });
}

const server = http.createServer((req, res) => {
  let pathname;
  try {
    pathname = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);
  } catch {
    return sendText(res, 400, 'Bad request');
  }
  if (pathname === '/' || pathname === '/index.html')
    return serveFile(res, path.join(VIEWER, 'index.html'));
  if (pathname.startsWith('/output/'))
    return serveFile(res, resolveUnder(OUTPUT, pathname.slice('/output/'.length)));
  if (pathname.startsWith('/cesium/'))
    return serveFile(res, resolveUnder(CESIUM, pathname.slice('/cesium/'.length)));
  if (pathname === '/health')
    return sendText(res, 200, 'ok');
  sendText(res, 404, 'Not found: ' + pathname);
});

let port = Number(process.env.PORT || process.argv[2] || 8765);
function listen() {
  server.listen(port, '127.0.0.1', () => {
    const base = `http://127.0.0.1:${port}/`;
    try { fs.writeFileSync(path.join(VIEWER, 'port.txt'), String(port)); } catch { /* ignore */ }
    console.log('Cesium viewer : ' + base);
    console.log('tileset       : ' + base + 'output/ljdd_fine_default_3dtiles/tileset.json');
    console.log('output dir    : ' + OUTPUT);
    console.log('cesium build  : ' + CESIUM);
  });
}
server.on('error', (err) => {
  if (err.code === 'EADDRINUSE' && port < 8800) {
    port += 1;
    setTimeout(listen, 50);
  } else {
    console.error('server error:', err);
    process.exit(1);
  }
});
listen();
