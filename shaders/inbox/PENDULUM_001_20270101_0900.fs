/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped ranks of luminous weighted orbs swing on slender overhead tethers along opposite side rails, braiding polyrhythmic arcs while preserving an untouched black canyon dead center." }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    float audioShaped = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float side = (mod(fi, 2.0) == 0.0) ? -1.0 : 1.0;
        float pivotX = side * (0.35 + 0.02 * fi);
        float pivotY = 0.5;
        vec2 pivot = vec2(pivotX, pivotY);
        
        float freq = 0.8 + fi * uDetune;
        float angle = 0.6 * sin(t * freq + fi * 0.4) * (1.0 + 0.3 * audioShaped);
        float lengthString = 0.4 + 0.02 * mod(fi * 3.0, 5.0);
        vec2 orbPos = pivot + lengthString * vec2(sin(angle), -cos(angle));
        
        // Thread SDF
        vec2 pa = uv - pivot, ba = orbPos - pivot;
        float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
        float dThread = length(pa - ba * h);
        float threadInt = smoothstep(0.003, 0.0, dThread) * 0.35;
        
        // Orb SDF
        float dOrb = length(uv - orbPos);
        float orbRadius = uOrbSize * (1.0 + 0.5 * audioShaped);
        float orbInt = smoothstep(orbRadius, orbRadius - 0.004, dOrb);
        
        vec3 orbCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.7, 0.2, 0.9), fract(fi * 0.37));
        col += threadInt * vec3(0.2, 0.6, 0.9) + orbInt * orbCol * (1.0 + 2.0 * audioShaped);
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
