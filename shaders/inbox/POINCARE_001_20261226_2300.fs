/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Infinite polygonal tiles compress densely toward the golden boundary rim through recursive circular inversions.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
vec2 invertCircle(vec2 p, vec2 center, float radius) { vec2 d = p - center; float r2 = max(dot(d, d), 1e-5); return center + d * (radius * radius / r2); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.0) * uAudioGain;
    
    uv *= (1.0 / uScale) * (1.0 - bass * 0.08);
    float r = length(uv);
    if (r > 0.995) {
        gl_FragColor = vec4(vec3(0.02, 0.02, 0.03), 1.0);
        return;
    }
    
    vec2 p = uv;
    float invCount = 0.0;
    const int MAX_ITER = 12;
    for (int i = 0; i < MAX_ITER; i++) {
        if (length(p) > 1.2) break;
        p = invertCircle(p, vec2(1.2, 0.0), 1.0);
        p = abs(p);
        invCount += 1.0;
    }
    
    float pattern = sin(p.x * 10.0 + t) * cos(p.y * 10.0 - t);
    vec3 col = 0.5 + 0.5 * cos(invCount * uHueStep + vec3(0.0, 1.5, 3.0) + t);
    col *= abs(pattern) * uGlow;
    
    float rim = smoothstep(0.95, 0.99, r);
    vec3 gold = vec3(1.0, 0.84, 0.3); 
    col = mix(col, gold * 2.0, rim);
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
