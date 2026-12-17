/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticOctave(vec2 uv, float t, float shift) {
    vec2 p = uv;
    for(int i=1; i<4; i++) {
        float fi = float(i);
        p.x += sin(p.y * fi + t + shift) * uWarp;
        p.y += cos(p.x * fi + t + shift) * uWarp;
    }
    float d = sin(p.x + p.y);
    return pow(1.0 / (abs(d) + 0.01), uGlow) * 0.015;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    vec2 st = uv * uScale;
    float disp = uDispersion + audio * 0.03;
    
    float r = causticOctave(st, t, 0.0);
    float g = causticOctave(st, t, disp);
    float b = causticOctave(st, t, disp * 2.0);
    
    vec3 col = vec3(r, g, b);
    col *= vec3(0.2, 0.8, 1.0) * 1.5 + audio * 0.5;
    col += vec3(0.5, 0.1, 0.8) * length(col);
    
    gl_FragColor = vec4(col, 1.0);
}
