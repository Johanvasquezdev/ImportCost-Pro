"""Loopback fixture only. Test-only TLS cert files supplied by caller; no external inference."""
import ssl,json,http.server,sys
class Fixture(http.server.BaseHTTPRequestHandler):
    def do_POST(self):
        assert self.path=='/v1/chat/completions'
        assert self.headers['Authorization']=='Bearer synthetic-test-only'
        body=json.loads(self.rfile.read(int(self.headers['Content-Length'])))
        assert body['model']=='synthetic-vision' and body['max_tokens']==700 and 'tools' not in body
        output={"fields":[{"field":"name","value":"Test keyboard","evidence":"Test keyboard","confidence":"high"},{"field":"price","value":"29.99","evidence":"USD 29.99","confidence":"high"},{"field":"currency","value":"USD","evidence":"USD 29.99","confidence":"high"}]}
        data=json.dumps({"choices":[{"message":{"content":json.dumps(output)}}]}).encode()
        self.send_response(200);self.send_header('Content-Type','application/json');self.send_header('Content-Length',str(len(data)));self.end_headers();self.wfile.write(data)
    def log_message(self,*args):pass
server=http.server.HTTPServer(('127.0.0.1',54497),Fixture)
ctx=ssl.SSLContext(ssl.PROTOCOL_TLS_SERVER);ctx.load_cert_chain(sys.argv[1],sys.argv[2]);server.socket=ctx.wrap_socket(server.socket,server_side=True);server.serve_forever()
