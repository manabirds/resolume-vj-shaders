/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] An aperiodic Penrose quasicrystal lattice carved from black obsidian glass reveals interlocking golden-ratio ridges glowing with cyan and champagne hues.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

float penroseWaves(vec2 p, float t, out float ridgeMin) {
    float s = 0.0;
    ridgeMin = 10.0;
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
        float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6);
        s += w;
        ridgeMin = min(ridgeMin, abs(w));
    }
    return s;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapedFft(audioBass, TIME, 1.5) * uAudioGain;
    
    vec2 p = uv * (uScale - bass * 0.5);
    float ridgeMin;
    penroseWaves(p, t, ridgeMin);
    
    float ridge = smoothstep(0.12, 0.0, ridgeMin);
    vec3 cyanCol = vec3(0.02, 0.75, 0.95);
    vec3 goldCol = vec3(0.96, 0.77, 0.41);
    vec3 ridgeCol = mix(cyanCol, goldCol, uGoldMix) * ridge * uGlow * 4.0;
    
    vec3 col = vec3(0.02, 0.03, 0.07) + ridgeCol;
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
