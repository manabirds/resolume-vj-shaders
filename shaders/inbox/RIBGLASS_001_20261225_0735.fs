/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Iridescent liquid light refracted through vertical fluted ribbed glass pillars", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float rib = sin(uv.x * uRibs + t);
    vec2 refUv = uv + vec2(rib * uRefraction, 0.0);
    
    vec3 col = vec3(0.5) + vec3(0.5) * cos(uIridescence * vec3(1.0, 2.0, 3.0) + refUv.y * 3.0 + t);
    col += vec3(0.1, 0.4, 0.8) * pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    gl_FragColor = vec4(col, 1.0);
}
