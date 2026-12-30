/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-axis galvanometer laser paths whip across dark corner voids in mirrored butterfly vectors, igniting pinpoint white thermal flares wherever high-speed beams brake sharply at vertices. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    dwell = exp(-length(p - a) * 32.0) + exp(-length(p - b) * 32.0);
    return length(pa - ba * h);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
    float idleLfo = 0.2 + 0.15 * sin(timeVal * freqHz * 6.2831853);
    return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    
    float bass = shapedFft(audioBass, TIME, 0.5) * uAudioGain;
    float med = shapedFft(audioMed, TIME, 1.0) * uAudioGain;
    float high = shapedFft(audioHigh, TIME, 2.0) * uAudioGain;
    
    // Mirrored galvo deflection plane
    vec2 p = vec2(abs(uv.x), uv.y);
    
    vec3 col = vec3(0.0);
    vec3 beamCyan = vec3(0.0, 0.95, 1.0);
    vec3 beamMagenta = vec3(1.0, 0.1, 0.75);
    vec3 colA = mix(beamCyan, beamMagenta, high);
    
    vec2 prevPt = vec2(0.08, 0.0);
    for (int i = 1; i <= 8; i++) {
        float fi = float(i);
        float phaseOff = fi * 0.55 + t;
        float sweep = 0.25 + med * 0.15;
        
        vec2 nextPt = vec2(
            (0.15 + fi * 0.08 * uSpread) * (0.8 + 0.3 * sin(phaseOff * 1.5)),
            sin(phaseOff * 2.0) * (0.2 + fi * 0.07 * uSpread) + (fi - 4.5) * 0.06
        );
        
        float dwell = 0.0;
        float d = sdSegmentDwell(p, prevPt, nextPt, dwell);
        
        float beam = smoothstep(0.005, 0.0, d) * (1.2 + bass * 0.8);
        float halo = (uGlow * 0.004) / (d + 0.003);
        float hotSpot = dwell * uDwell * (1.5 + bass);
        
        col += colA * (beam + halo);
        col += vec3(1.0, 1.0, 1.0) * hotSpot;
        
        prevPt = nextPt;
    }
    
    // Center aperture protect
    col *= smoothstep(0.12, 0.25, length(uv));
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
