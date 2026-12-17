/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float causticPattern(vec2 p, float t) {
    vec2 q = p;
    for (int i = 0; i < 3; i++) {
        p += sin(p.yx * uWarp + vec2(t, -t)) + cos(p.xy * uWarp + vec2(-t, t));
        p *= rot(0.5);
    }
    float d = length(sin(p) + cos(q));
    return pow(1.0 / (abs(d - 1.0) + 0.01), uGlow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    vec2 p = uv * uScale;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float cR = causticPattern(p + vec2(uDispersion, 0.0), t);
    float cG = causticPattern(p, t + audioBoost * 0.2);
    float cB = causticPattern(p - vec2(uDispersion, 0.0), t);
    
    vec3 col = vec3(cR, cG, cB) * 0.3;
    
    col += vec3(0.1, 0.4, 0.8) * (1.0 - length(uv) * 0.5);
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}
