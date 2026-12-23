/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Heavy, architectural Techno & Industrial VJ visual with 2.5D SDF normal lighting.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGateSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (3.14159 / 4.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv *= uScale;
    vec2 gv = fract(uv) - 0.5;
    
    float audio = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    float gate = abs(sin(t * uGateSpeed + audio * 2.0));
    
    float box = max(abs(gv.x), abs(gv.y));
    float innerBox = max(abs(gv.x + gate * 0.1), abs(gv.y - gate * 0.1));
    
    float structure = smoothstep(0.48, 0.45, box) - smoothstep(0.3, 0.28, innerBox);
    
    vec3 col = vec3(0.15, 0.18, 0.22) * structure;
    col += vec3(1.0, 0.2, 0.1) * (1.0 - smoothstep(0.02, 0.05, abs(innerBox - 0.3))) * (1.0 + audio * 2.0);
    
    gl_FragColor = vec4(col, 1.0);
}
