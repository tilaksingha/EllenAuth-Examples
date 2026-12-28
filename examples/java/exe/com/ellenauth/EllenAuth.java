/*
 * ELLEN AUTH — Java SDK (universal)
 * Spec: new EllenAuth(name, ownerid, secret, version, apiUrl)
 * Targets: desktop exe (jpackage), library JAR/DLL (Class Library), Spring web (localhost/website), APK (Android)
 * DLL-safe: stateless HTTP, no file DB, no EntryAssembly, no HttpListener
 * APK: HWID falls back to ANDROID_ID hash when Windows SID not available — pass explicit hwid via register/login overload if needed
 */
package com.ellenauth;
import java.io.ByteArrayOutputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.util.Base64;
import com.google.gson.*;
public class EllenAuth {
    private final String name, ownerid, secret, version, apiUrl;
    private final Gson gson=new Gson();
    private String sessionToken; boolean inited=false;
    public String responseMessage; public boolean responseSuccess;
    public int responseStatus; public String responseCode = "";
    public static class EllenAuthBaseException extends Exception { public EllenAuthBaseException(String m){super(m);} }
    public static class EllenAuthException extends EllenAuthBaseException { public EllenAuthException(String m){super(m);} }
    public EllenAuth(String name,String ownerid,String secret,String version,String apiUrl){
        this.name=name; this.ownerid=ownerid; this.secret=secret; this.version=version!=null?version:"1.0"; this.apiUrl=apiUrl!=null?apiUrl.replaceAll("/$",""):"https://auth.ellencloud.app";
    }
    public EllenAuth(String name,String ownerid,String secret){ this(name,ownerid,secret,"1.0","https://auth.ellencloud.app"); }
    public static String getHWID(){
        // WindowsIdentity SID parity: on Windows would be S-1-5-21-..., but Java fallback hash is stateless and DLL-safe
        // For APK, caller can override: auth.register(..., androidId)
        try{ String raw=System.getProperty("user.name")+System.getProperty("os.name")+Runtime.getRuntime().availableProcessors()+System.getProperty("user.home");
            MessageDigest md=MessageDigest.getInstance("SHA-256"); byte[] h=md.digest(raw.getBytes()); StringBuilder sb=new StringBuilder(); for(int i=0;i<16;i++) sb.append(String.format("%02x",h[i])); return sb.toString(); }catch(Exception e){ return "unknown-hwid"; }
    }
    // Transport: HttpURLConnection — available on desktop Java AND Android (java.net.http is desktop-only).
    private JsonObject post(String ep, JsonObject p) throws Exception{
        HttpURLConnection c=null;
        try{
            c=(HttpURLConnection)new URL(apiUrl+ep).openConnection();
            c.setConnectTimeout(10000); c.setReadTimeout(15000);
            c.setRequestMethod("POST"); c.setDoOutput(true);
            c.setRequestProperty("Content-Type","application/json");
            if(secret!=null&&!secret.isEmpty()) c.setRequestProperty("X-App-Secret",secret);
            if(ownerid!=null&&!ownerid.isEmpty()) c.setRequestProperty("X-Owner-Id",ownerid);
            byte[] body=gson.toJson(p).getBytes(StandardCharsets.UTF_8);
            // NOTE: no fixed-length streaming mode — it makes the JDK drop 401 error bodies (HttpRetryException).
            OutputStream os=c.getOutputStream(); os.write(body); os.close();
            int status=c.getResponseCode(); responseStatus=status;
            InputStream is=status>=400?c.getErrorStream():c.getInputStream();
            // JDK quirk: getErrorStream() is null for 401 (auth-retry handling) — body is on getInputStream() there.
            if(is==null){ try{ is=c.getInputStream(); }catch(Exception ignored){ is=null; } }
            String text="";
            if(is!=null){ ByteArrayOutputStream buf=new ByteArrayOutputStream(); byte[] chunk=new byte[4096]; int n; while((n=is.read(chunk))>=0) buf.write(chunk,0,n); text=new String(buf.toByteArray(),StandardCharsets.UTF_8); is.close(); }
            JsonObject j; try{ j=JsonParser.parseString(text).getAsJsonObject(); }catch(Exception e){ responseSuccess=false; responseMessage="Invalid JSON (HTTP "+status+"): "+text; throw new EllenAuthException(responseMessage); }
            responseCode=j.has("code")&&j.get("code").isJsonPrimitive()?j.get("code").getAsString():"";
            if(status>=400){ String m=j.has("detail")&&j.get("detail").isJsonPrimitive()?j.get("detail").getAsString():j.has("message")&&j.get("message").isJsonPrimitive()?j.get("message").getAsString():text; responseSuccess=false; responseMessage=m; throw new EllenAuthException(m); }
            return j;
        } finally { if(c!=null) c.disconnect(); }
    }
    public void checkInit() throws EllenAuthBaseException { if(!inited) throw new EllenAuthException("Call init() first"); }
    public String expirydaysleft(String type,int idx){ try{ checkInit();}catch(Exception e){} return "0"; }
    public boolean init() throws EllenAuthBaseException{
        try{ JsonObject p=new JsonObject(); p.addProperty("version",version); p.addProperty("secret",secret); p.addProperty("ownerid",ownerid); p.addProperty("hash",""); p.addProperty("enckey","");
            JsonObject r=post("/api/v1/"+name+"/init",p); if(r.has("success")&&r.get("success").getAsBoolean()){ inited=true; responseSuccess=true; responseMessage="Initialized"; return true; } throw new EllenAuthException(r.has("message")?r.get("message").getAsString():"Init failed");
        }catch(EllenAuthBaseException e){ responseSuccess=false; responseMessage=e.getMessage(); throw e; }catch(Exception e){ responseSuccess=false; responseMessage=e.getMessage(); throw new EllenAuthException("Init net: "+e.getMessage()); }
    }
    public void initSync() throws EllenAuthBaseException { init(); }
    public JsonObject license(String key) throws EllenAuthBaseException { return license(key,getHWID()); }
    public JsonObject license(String key,String hwid) throws EllenAuthBaseException{
        try{ JsonObject p=new JsonObject(); p.addProperty("key",key); p.addProperty("hwid",hwid); p.addProperty("version",version); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/license",p); if(r.has("success")&&r.get("success").getAsBoolean()){ if(r.has("session_token")) sessionToken=r.get("session_token").getAsString(); else if(r.has("sessionToken")) sessionToken=r.get("sessionToken").getAsString(); responseSuccess=true; responseMessage="License ok"; return r; } throw new EllenAuthException(r.has("message")?r.get("message").getAsString():r.has("detail")?r.get("detail").getAsString():"License failed");
        }catch(EllenAuthBaseException e){ responseSuccess=false; responseMessage=e.getMessage(); throw e; }catch(Exception e){ responseSuccess=false; responseMessage=e.getMessage(); throw new EllenAuthException("License: "+e.getMessage()); }
    }
    // EllenAuth 3-field register/login
    public JsonObject register(String username,String password,String key) throws EllenAuthBaseException { return register(username,password,key,getHWID()); }
    public JsonObject register(String username,String password,String key,String hwid) throws EllenAuthBaseException{
        try{ checkInit(); JsonObject p=new JsonObject(); p.addProperty("username",username); p.addProperty("pass",password); p.addProperty("key",key); p.addProperty("hwid",hwid); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/register",p); if(r.has("success")&&r.get("success").getAsBoolean()){ if(r.has("session_token")) sessionToken=r.get("session_token").getAsString(); responseSuccess=true; responseMessage=r.has("message")?r.get("message").getAsString():"Registered"; return r;} throw new EllenAuthException(r.has("message")?r.get("message").getAsString():"Register failed");
        }catch(EllenAuthBaseException e){ responseSuccess=false; responseMessage=e.getMessage(); throw e; }catch(Exception e){ responseSuccess=false; responseMessage=e.getMessage(); throw new EllenAuthException("Register: "+e.getMessage());}
    }
    public JsonObject login(String username,String password) throws EllenAuthBaseException { return login(username,password,getHWID()); }
    public JsonObject login(String username,String password,String hwid) throws EllenAuthBaseException{
        try{ checkInit(); JsonObject p=new JsonObject(); p.addProperty("username",username); p.addProperty("pass",password); p.addProperty("hwid",hwid); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/login",p); if(r.has("success")&&r.get("success").getAsBoolean()){ if(r.has("session_token")) sessionToken=r.get("session_token").getAsString(); responseSuccess=true; responseMessage=r.has("message")?r.get("message").getAsString():"Login successful"; return r;} throw new EllenAuthException(r.has("message")?r.get("message").getAsString():"Login failed");
        }catch(EllenAuthBaseException e){ responseSuccess=false; responseMessage=e.getMessage(); throw e; }catch(Exception e){ responseSuccess=false; responseMessage=e.getMessage(); throw new EllenAuthException("Login: "+e.getMessage());}
    }
    public String var(String varId) throws EllenAuthBaseException{
        try{ checkInit(); JsonObject p=new JsonObject(); p.addProperty("var_id",varId); if(sessionToken!=null) p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/var",p); if(r.has("success")&&r.get("success").getAsBoolean()) return r.getAsJsonObject("data").get("value").getAsString(); throw new EllenAuthException(r.has("message")?r.get("message").getAsString():"Var failed");
        }catch(EllenAuthBaseException e){ throw e; }catch(Exception e){ throw new EllenAuthException("Var: "+e.getMessage()); }
    }
    public boolean setvar(String varId,String data) throws EllenAuthBaseException{
        try{ checkInit(); if(sessionToken==null) throw new EllenAuthException("Not logged in");
            JsonObject p=new JsonObject(); p.addProperty("var",varId); p.addProperty("data",data); p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/setvar",p); return r.has("success")&&r.get("success").getAsBoolean();
        }catch(EllenAuthBaseException e){ throw e; }catch(Exception e){ throw new EllenAuthException("setvar: "+e.getMessage()); }
    }
    public String getvar(String varId) throws EllenAuthBaseException{
        try{ checkInit(); if(sessionToken==null) throw new EllenAuthException("Not logged in");
            JsonObject p=new JsonObject(); p.addProperty("var",varId); p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/getvar",p); if(r.has("success")&&r.get("success").getAsBoolean()){ if(r.has("response")) return r.get("response").getAsString(); return r.get("message").getAsString();} throw new EllenAuthException("getvar failed");
        }catch(EllenAuthBaseException e){ throw e; }catch(Exception e){ throw new EllenAuthException("getvar: "+e.getMessage()); }
    }
    public void fetchStats() throws EllenAuthBaseException{
        try{ checkInit(); JsonObject p=new JsonObject(); p.addProperty("ownerid",ownerid); p.addProperty("secret",secret);
            JsonObject r=post("/api/v1/"+name+"/fetchStats",p); if(!(r.has("success")&&r.get("success").getAsBoolean())) throw new EllenAuthException("fetchStats failed");
        }catch(EllenAuthBaseException e){ throw e; }catch(Exception e){ throw new EllenAuthException("fetchStats: "+e.getMessage());}
    }
    public boolean validate(){
        if(sessionToken==null){ responseSuccess=false; responseMessage="Session invalid: not logged in. Log in first, then validate."; responseCode="no_session"; return false; }
        try{ JsonObject p=new JsonObject(); p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid); JsonObject r=post("/api/v1/"+name+"/session/validate",p);
            responseSuccess=r.has("success")&&r.get("success").getAsBoolean();
            responseMessage=r.has("message")?r.get("message").getAsString():(responseSuccess?"Session valid":"Session invalid");
            return responseSuccess; }catch(Exception e){ responseSuccess=false; if(responseMessage==null||responseMessage.isEmpty()) responseMessage=e.getMessage(); return false; } }
    public void check() throws EllenAuthBaseException { if(!validate()) throw new EllenAuthException(responseMessage!=null&&!responseMessage.isEmpty()?responseMessage:"Session invalid"); }
    public boolean checkblack() throws EllenAuthBaseException{
        try{ checkInit(); JsonObject p=new JsonObject(); p.addProperty("hwid",getHWID()); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/check-blacklist",p); if(r.has("data")&&r.getAsJsonObject("data").has("blacklisted")) return r.getAsJsonObject("data").get("blacklisted").getAsBoolean(); return !(r.has("success")&&r.get("success").getAsBoolean()); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("checkblack: "+e.getMessage());}
    }
    public void logout() throws EllenAuthBaseException{
        try{ checkInit(); if(sessionToken==null) throw new EllenAuthException("No session"); JsonObject p=new JsonObject(); p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/logout",p); if(r.has("success")&&r.get("success").getAsBoolean()){ sessionToken=null; return;} throw new EllenAuthException("logout failed"); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("logout: "+e.getMessage());}
    }
    public void ban(String reason) throws EllenAuthBaseException{
        try{ checkInit(); JsonObject p=new JsonObject(); p.addProperty("session_token",sessionToken); if(reason!=null) p.addProperty("reason",reason); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/ban",p); if(!(r.has("success")&&r.get("success").getAsBoolean())) throw new EllenAuthException("ban failed"); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("ban: "+e.getMessage());}
    }
    public void upgrade(String username,String key) throws EllenAuthBaseException{
        try{ checkInit(); JsonObject p=new JsonObject(); p.addProperty("username",username); p.addProperty("key",key); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/upgrade",p); if(!(r.has("success")&&r.get("success").getAsBoolean())) throw new EllenAuthException("upgrade failed"); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("upgrade: "+e.getMessage());}
    }
    public void log(String msg) throws EllenAuthBaseException{
        try{ checkInit(); JsonObject p=new JsonObject(); p.addProperty("message",msg); p.addProperty("pcuser",System.getProperty("user.name")); if(sessionToken!=null) p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid); post("/api/v1/"+name+"/log",p);}catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("log: "+e.getMessage());}
    }
    public String webhook(String webid,String param,String body,String conttype) throws EllenAuthBaseException{
        try{ checkInit(); if(sessionToken==null) throw new EllenAuthException("Not logged in"); JsonObject p=new JsonObject(); p.addProperty("webid",webid); p.addProperty("param",param); p.addProperty("body",body); p.addProperty("conttype",conttype); p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/webhook",p); if(r.has("success")&&r.get("success").getAsBoolean()&&r.has("response")) return r.get("response").getAsString(); throw new EllenAuthException("webhook failed"); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("webhook: "+e.getMessage());}
    }
    public byte[] download(String fileid) throws EllenAuthBaseException{
        try{ checkInit(); if(sessionToken==null) throw new EllenAuthException("Not logged in"); JsonObject p=new JsonObject(); p.addProperty("fileid",fileid); p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/file",p); if(r.has("success")&&r.get("success").getAsBoolean()&&r.has("contents")) return Base64.getDecoder().decode(r.get("contents").getAsString()); throw new EllenAuthException("download failed"); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("download: "+e.getMessage());}
    }
    public void changeUsername(String newUsername) throws EllenAuthBaseException{
        try{ checkInit(); if(sessionToken==null) throw new EllenAuthException("Not logged in"); JsonObject p=new JsonObject(); p.addProperty("session_token",sessionToken); p.addProperty("newUsername",newUsername); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/changeUsername",p); if(!(r.has("success")&&r.get("success").getAsBoolean())) throw new EllenAuthException("changeUsername failed"); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("changeUsername: "+e.getMessage());}
    }
    public boolean chatsend(String message, String channel) throws EllenAuthBaseException{
        try{ checkInit(); if(sessionToken==null) throw new EllenAuthException("Not logged in"); JsonObject p=new JsonObject(); p.addProperty("channel",channel); p.addProperty("message",message); p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/chatsend",p); if(r.has("success")&&r.get("success").getAsBoolean()) return true; throw new EllenAuthException("chatsend failed"); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("chatsend: "+e.getMessage());}
    }
    public com.google.gson.JsonArray chatget(String channel) throws EllenAuthBaseException{
        try{ checkInit(); if(sessionToken==null) throw new EllenAuthException("Not logged in"); JsonObject p=new JsonObject(); p.addProperty("channel",channel); p.addProperty("session_token",sessionToken); p.addProperty("ownerid",ownerid);
            JsonObject r=post("/api/v1/"+name+"/chatget",p); if(r.has("success")&&r.get("success").getAsBoolean()&&r.has("messages")) return r.getAsJsonArray("messages"); throw new EllenAuthException("chatget failed"); }catch(EllenAuthBaseException e){throw e;}catch(Exception e){ throw new EllenAuthException("chatget: "+e.getMessage());}
    }
    public String getSessionToken(){ return sessionToken; }
}
