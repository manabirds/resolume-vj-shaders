/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A continuous single-stroke Hilbert fractal circuit traces intricate orthogonal turns across pitch-black space as blazing light pulses race sequentially along its unbroken path.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 4.0, "MIN": 3.0, "MAX": 5.0 },
    { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    
    vec2 p = uv + 0.5;
    if (p.x < 0.0 || p.x > 1.0 || p.y < 0.0 || p.y > 1.0) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float bass = shapeAudio(uAudioLow) + shapeAudio(audioBass) * 0.7;
    int order = int(clamp(uOrder, 3.0, 5.0));
    
    vec2 ip = floor(p * 4.0);
    vec2 fp = fract(p * 4.0);
    
    float d = 0.0;
    float totalD = 0.0;
    vec2 cur = p;
    float minDist = 1.0;
    
    for (int i = 0; i < 4; i++) {
        cur = cur * 2.0;
        vec2 id = floor(cur);
        cur = fract(cur);
        int rx = int(id.x);
        int ry = int(id.y);
        totalD = totalD * 4.0 + float((3 * rx) ^ ry);
        if (ry == 0) {
            if (rx == 1) { cur = 1.0 - cur; }
            cur = cur.yx;
        }
        minDist = min(minDist, length(cur - 0.5));
    }
    
    float fw = max(fwidth(minDist), 1e-4);
    float line = smoothstep(uLineWidth + fw, uLineWidth - fw, minDist);
    
    float normPath = fract(totalD / 256.0);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float pulse = fract(normPath * uPulseCount - t * 0.5);
    float pulseSpark = exp(-abs(pulse - 0.5) * 20.0) * (1.0 + bass * 2.0);
    
    vec3 cCyan = vec3(0.05, 0.85, 1.0);
    vec3 cIndigo = vec3(0.3, 0.2, 0.9);
    vec3 cWhite = vec3(1.0);
    
    vec3 col = mix(cIndigo, cCyan, line) * (line * 0.6);
    col += cWhite * pulseSpark * line * 1.5;
    col *= uGlow;

    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
