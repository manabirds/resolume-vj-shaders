/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding concentric energy shockwaves with chromatic dispersion spikes ripple outward across a pure pitch-black background.",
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
    float kick = shapeAudio(max(uAudioLow, audioBass));
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;

    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    // Angular jagged displacement for electric blast crests
    float spikes = abs(sin(theta * 12.0 + t * 4.0)) * 0.5 + abs(cos(theta * 28.0 - t * 2.0)) * 0.5;
    float dispOffset = spikes * uJaggedness;

    vec3 col = vec3(0.0);
    const int MAX_RINGS = 4;
    for (int i = 0; i < MAX_RINGS; i++) {
        if (float(i) >= uWaves) continue;
        float phaseOffset = float(i) * 0.25;
        float cycle = fract((TIME * uSpeed * 0.3) + phaseOffset);
        float targetRadius = (cycle * 1.1) + kick * 0.15;
        float fade = smoothstep(1.1, 0.3, cycle) * smoothstep(0.0, 0.08, cycle);

        // 3-band chromatic aberration offset
        float distR = abs(r - (targetRadius - uDispersion + dispOffset));
        float distG = abs(r - (targetRadius + dispOffset));
        float distB = abs(r - (targetRadius + uDispersion + dispOffset));

        float lineW = 0.012 + kick * 0.01;
        float ringR = exp(-distR * 75.0) + (lineW / (distR + lineW));
        float ringG = exp(-distG * 75.0) + (lineW / (distG + lineW));
        float ringB = exp(-distB * 75.0) + (lineW / (distB + lineW));

        vec3 ringCol = vec3(ringR * 0.9, ringG * 1.1, ringB * 1.4) * fade;
        col += ringCol * (1.0 + kick * 2.0);
    }

    // Hot core flare
    float core = exp(-r * 22.0) * (0.8 + kick * 2.5);
    col += vec3(core * 1.0, core * 0.9, core * 1.2);

    // Tonemap & Black floor cut
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
