#!/usr/bin/env python3
"""Kursor desktop for GNOME. No system-wide writes."""
import base64
import hashlib
import json
import os
from pathlib import Path
import struct

ROOT = Path(os.environ.get("XDG_CONFIG_HOME",Path.home()/".config"))/"kursor"
ICONS = Path(os.environ.get("XDG_DATA_HOME",Path.home()/".local/share"))/"icons"
THEMES = ["Kursor Pixel","Pixel Neve","Pixel Grafite","Pixel Aurora","Pixel Matcha","Pixel Sakura"]
ALIASES = [
    "left_ptr default arrow top_left_arrow", "help question_arrow whats_this",
    "progress left_ptr_watch half-busy", "wait watch", "crosshair cross tcross",
    "text xterm vertical-text", "pencil", "not-allowed forbidden crossed_circle no-drop",
    "ns-resize n-resize s-resize sb_v_double_arrow top_side bottom_side row-resize size_ver",
    "ew-resize e-resize w-resize sb_h_double_arrow left_side right_side col-resize size_hor",
    "nwse-resize nw-resize se-resize top_left_corner bottom_right_corner size_fdiag",
    "nesw-resize ne-resize sw-resize top_right_corner bottom_left_corner size_bdiag",
    "move fleur all-scroll size_all", "center_ptr up_arrow",
    "pointer hand hand1 hand2 pointing_hand link", "pin", "person"
]

def store(name, value):
    ROOT.mkdir(parents=True,exist_ok=True)
    file=ROOT/(name+".json")
    tmp=file.with_suffix(".tmp")
    tmp.write_text(json.dumps(value),encoding="utf8")
    tmp.replace(file)

def read(name):
    file=ROOT/(name+".json")
    return json.loads(file.read_text(encoding="utf8")) if file.exists() else None

def install(req):
    size,theme=req["size"],req["theme"]
    if not 12<=size<=64 or not 0<=theme<=9999 or len(req["files"])!=17:
        raise ValueError("Invalid cursor set")
    title=THEMES[theme] if theme<len(THEMES) else req["title"]
    if not title.strip() or len(title)>28 or not all(c.isalnum() or c in " _().-" for c in title):
        raise ValueError("Invalid name")
    blobs=[base64.b64decode(item,validate=True) for item in req["files"]]
    for i,b in enumerate(blobs):
        count=12 if i in (2,3) else 1
        if struct.unpack_from("<4sIII",b)!=(b"Xcur",16,65536,count):
            raise ValueError("Invalid Xcursor")
        for j in range(count):
            kind,n,pos=struct.unpack_from("<III",b,16+j*12)
            if kind!=0xfffd0002 or n!=size or pos+36+4*size*size>len(b):
                raise ValueError("Invalid frame")
    tag=hashlib.sha256(b"".join(blobs)).hexdigest()[:16]
    name=f"Kursor-{theme}-{size}-{tag}"
    folder=ICONS/name/"cursors"
    folder.mkdir(parents=True,exist_ok=True)
    (folder.parent/"index.theme").write_text(
        f"[Icon Theme]\nName={title} {size} px\nInherits=Adwaita\n",encoding="utf8")
    for names,b in zip(ALIASES,blobs):
        for alias in names.split():
            file=folder/alias
            if not file.exists() or file.read_bytes()!=b:
                file.write_bytes(b)
    return [name,size]

def display(pair):
    if not pair:return None
    name,n=pair
    if name.startswith("Kursor-") and name.split("-")[1].isdigit():
        i=int(name.split("-")[1])
        if i<len(THEMES):return f"{THEMES[i]} {n} px"
        if name.count("-")==3 and all(c.isalnum() or c=="-" for c in name):
            info=ICONS/name/"index.theme"
            if info.is_file():
                for line in info.read_text(encoding="utf8").splitlines():
                    if line.startswith("Name="):return line[5:]
    return f"{name} {n} px"

def run():
    import gi
    gi.require_version("Gtk","3.0")
    gi.require_version("WebKit2","4.1")
    from gi.repository import Gio,Gtk,WebKit2
    config=Gio.Settings.new("org.gnome.desktop.interface")
    def state():
        return [config.get_string("cursor-theme"),config.get_int("cursor-size")]
    def apply(pair):
        config.delay()
        if not config.set_string("cursor-theme",pair[0]) or not config.set_int("cursor-size",pair[1]):
            config.revert()
            raise RuntimeError("GNOME bloqueou a alteração.")
        config.apply()
        Gio.Settings.sync()
        if state()!=pair:raise RuntimeError("GNOME não confirmou o tema.")
    def process(req):
        op=req["op"]
        if op=="prefs":
            store("studio",req["prefs"])
            return
        if op in ("apply","previous","original"):
            if "GNOME" not in os.environ.get("XDG_CURRENT_DESKTOP","").upper():
                raise RuntimeError("Nesta versão, o suporte Linux requer GNOME.")
            old=state()
            new=install(req) if op=="apply" else read(op)
            if not read("original"):store("original",old)
            try:
                apply(new)
                store("previous",old)
            except Exception:
                apply(old)
                raise
        return dict(op=op,active=display(state()),previous=display(read("previous")),
                    original=display(read("original")),prefs=(read("studio") or read("prefs")) if op=="init" else None)
    def receive(manager,result):
        try:
            reply=process(json.loads(result.get_js_value().to_string()))
        except Exception as error:
            reply={"error":str(error)}
        if reply:
            script="window.kursorReceive("+json.dumps(reply)+")"
            view.evaluate_javascript(script,-1,None,None,None,None,None)
    window=Gtk.Window(title="Kursor")
    window.set_default_size(1000,720)
    window.connect("destroy",Gtk.main_quit)
    manager=WebKit2.UserContentManager()
    manager.connect("script-message-received::kursor",receive)
    manager.register_script_message_handler("kursor")
    view=WebKit2.WebView.new_with_user_content_manager(manager)
    view.connect("context-menu",lambda *args: True)
    view.load_html(Path(__file__).with_name("index.html").read_text(encoding="utf8"),"about:blank")
    window.add(view)
    window.show_all()
    Gtk.main()

if __name__=="__main__":
    run()
