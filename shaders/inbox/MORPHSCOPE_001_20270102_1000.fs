/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A razor-sharp CRT phosphor oscilloscope ring floats over pure black while smoothly snapping between a taut circle and curved multi-point star lobes around an untouched circular center safe zone.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.785398, 6.2831853);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float bassMod = shapedFft(audioBass, TIME, 1.5) * uAudioGain;
    float morphVal = clamp(uMorph + 0.25 * sin(t) * bassMod, 0.0, 1.0);
    
    float radiusTarget = 0.35 + 0.15 * morphVal * cos(uPoints * theta);
    float d = abs(r - radiusTarget);
    float aa = fwidth(d);
    
    vec3 col = vec3(0.0);
    if (r > uCenterGap) {
        float trace = 1.0 - smoothstep(0.0, max(aa * 2.0, 0.015), d);
        col = mix(vec3(1.0, 0.7, 0.28), vec3(0.13, 0.83, 0.93), morphVal) * trace * uGlow;
    }
    
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
