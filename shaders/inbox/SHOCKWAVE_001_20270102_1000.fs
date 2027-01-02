/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric energy shockwaves erupt radially across pitch-black space, fracturing along jagged pressure spikes into razor-sharp red, green, and blue spectral fringes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = shapeAudio(uAudioLow) + shapeAudio(audioBass) * 0.7;
    float spikes = sin(theta * 12.0 + t) * cos(theta * 7.0 - t * 0.5);
    float ridge = pow(1.0 - abs(spikes), 3.0) * uJaggedness;

    vec3 col = vec3(0.0);
    for (int i = 0; i < 4; i++) {
        if (float(i) >= uWaves) break;
        float phaseOffset = float(i) * 0.25;
        float waveProg = fract((TIME * uSpeed * 0.3) + phaseOffset);
        float waveRadius = waveProg * (0.9 + 0.3 * kick) + ridge;
        
        float drR = abs(r - (waveRadius + uDispersion));
        float drG = abs(r - waveRadius);
        float drB = abs(r - (waveRadius - uDispersion));

        float ringR = exp(-drR * (45.0 - 15.0 * kick)) * (1.0 - waveProg);
        float ringG = exp(-drG * (50.0 - 15.0 * kick)) * (1.0 - waveProg);
        float ringB = exp(-drB * (45.0 - 15.0 * kick)) * (1.0 - waveProg);

        col.r += ringR * 1.5 + ringG * 0.4;
        col.g += ringG * 1.3 + ringB * 0.3;
        col.b += ringB * 1.8 + ringR * 0.2;
    }

    col += vec3(0.9, 0.95, 1.0) * exp(-r * 30.0) * (0.8 + 2.0 * kick);
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
