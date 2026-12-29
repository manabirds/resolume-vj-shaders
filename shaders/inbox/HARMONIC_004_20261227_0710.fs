/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3-band FFT harmonic standing-wave strings with segmented DMX-style pixel chase and multi-layer core-halo bloom",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float cellPhaseHash(vec2 cell) {
    return fract(sin(dot(cell, vec2(41.3, 289.1))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float lowIn = max(audioBass, uAudioLow);
    float midIn = max(audioMed, uAudioMid);
    float highIn = max(audioHigh, uAudioHigh);
    float low = (lowIn > 0.0001) ? pow(clamp(lowIn, 0.0, 1.0), 2.5) : 0.0;
    float mid = (midIn > 0.0001) ? pow(clamp(midIn, 0.0, 1.0), 2.5) : 0.0;
    float high = (highIn > 0.0001) ? pow(clamp(highIn, 0.0, 1.0), 2.5) : 0.0;

    float xSpan = 0.85;
    float xNorm = clamp((uv.x + xSpan) / (2.0 * xSpan), 0.0, 1.0);
    float endMask = smoothstep(0.0, 0.03, xNorm) * smoothstep(1.0, 0.97, xNorm);

    float dmxIdx = floor(xNorm * 36.0);
    float dmxLocal = abs(fract(xNorm * 36.0) - 0.5);
    float dmxCellMask = smoothstep(0.48, 0.25, dmxLocal);

    vec3 col = vec3(0.0);
    float count = max(uStrings, 4.0);

    for (int i = 0; i < 16; i++) {
        if (float(i) < count) {
            float idx = float(i);
            float normY = idx / max(count - 1.0, 1.0);
            float yBase = mix(-0.38, 0.38, normY);

            float bandLow = (1.0 - smoothstep(0.0, 0.48, normY)) * low;
            float bandMid = (1.0 - abs(normY - 0.5) * 2.0) * mid;
            float bandHigh = smoothstep(0.52, 1.0, normY) * high;
            float bandEnergy = clamp(bandLow + bandMid + bandHigh, 0.0, 1.5);

            float mode = 1.0 + floor(mod(idx, uHarmonics));
            float omega = (1.0 + idx * 0.25) * 2.0;
            float disp = sin(3.14159265 * mode * xNorm) * sin(omega * t) * uAmplitude * (0.45 + bandEnergy * 1.45);

            float d = abs(uv.y - (yBase + disp));
            float fw = max(fwidth(d), 0.0005);
            float core = 1.0 - smoothstep(0.0, fw * 1.6 + 0.0025, d);
            float halo = exp(-d * 46.0) * 0.45;

            float chase = 0.5 + 0.5 * sin(dmxIdx * 0.45 - t * 4.0 + cellPhaseHash(vec2(dmxIdx, idx)) * 6.2831853);
            float dmxGain = mix(0.65, 1.25, chase * dmxCellMask);

            vec3 sCol = mix(vec3(0.12, 0.94, 1.15), vec3(0.62, 0.28, 1.18), normY);
            sCol = mix(sCol, vec3(0.95, 0.98, 1.05), core * 0.6);
            col += sCol * (core + halo) * dmxGain * endMask * (0.65 + bandEnergy * 1.1);
        }
    }

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
