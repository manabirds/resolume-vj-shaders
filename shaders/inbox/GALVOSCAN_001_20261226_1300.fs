/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis ILDA galvanometer laser scan wings display razor-sharp mirrored geometric shapes with hot white vertex dwell points.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    uv *= uSpread;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float bass = shapedFft(0.5, TIME, 1.0) * uAudioGain;
    
    float d = 1e5;
    float dwellSum = 0.0;
    
    for (int i = 0; i < 5; i++) {
        float fi = float(i);
        float ang = fi * 1.25668 + t;
        vec2 p1 = vec2(cos(ang), sin(ang)) * 0.4;
        vec2 p2 = vec2(cos(ang + 1.57), sin(ang + 1.57)) * (0.2 + bass * 0.1);
        float dw;
        float seg = sdSegmentDwell(uv, p1, p2, dw);
        d = min(d, seg);
        dwellSum += dw;
    }
    
    vec3 col = vec3(0.0, 0.9, 1.0) * (0.003 / (d + 0.001)) * uGlow;
    col += vec3(1.0, 1.0, 1.0) * dwellSum * uDwell;
    
    col = acesApprox(col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = layer3Alpha(col, 0.02, 0.08) * clamp(luma * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
