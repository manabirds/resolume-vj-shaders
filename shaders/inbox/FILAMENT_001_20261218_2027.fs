/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

float ridgedFBM(vec2 p, vec2 loop) {
    float v = 0.0, amp = 0.5;
    for (int i = 0; i < 4; i++) {
        float n = noise(p + loop);
        v += (1.0 - abs(n * 2.0 - 1.0)) * amp;
        p *= 2.1;
        amp *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 loopVec = vec2(cos(t), sin(t)) * 0.9;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float sym = max(uSymmetry, 1.0);
    a = mod(a, 6.2831853 / sym) - 3.14159265 / sym;
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    
    float rf = ridgedFBM(p, loopVec);
    float filament = pow(rf, uTightness * 0.4);
    
    float flash = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    filament *= (1.0 + flash * 2.5);
    
    vec3 colCore = vec3(0.9, 0.95, 1.0) * filament * 2.0;
    vec3 colGlow = vec3(0.1, 0.5, 1.0) * pow(rf, uTightness * 0.15) * 1.2;
    vec3 col = colCore + colGlow;
    col = col / (col + vec3(1.0));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
