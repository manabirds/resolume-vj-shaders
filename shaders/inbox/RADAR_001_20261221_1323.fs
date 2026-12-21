/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar Radar Sweep with Concentric Rings and Target Blips",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;

    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float rot = mod(loopT, TWO_PI);

    vec3 col = vec3(0.0);
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) + audioHigh * 0.5;

    // Range rings
    float ringPattern = abs(fract(r * uRings) - 0.5);
    float ringLine = smoothstep(0.06, 0.01, ringPattern) * smoothstep(0.48, 0.45, r);
    col += vec3(0.0, 0.35, 0.6) * ringLine * 0.7;

    // Reticle crosshair
    float crosshair = min(abs(uv.x), abs(uv.y));
    col += vec3(0.0, 0.6, 0.9) * smoothstep(0.003, 0.0, crosshair) * smoothstep(0.46, 0.44, r) * 0.6;

    // Rotating sweep beam & exponential wake
    float angleDiff = mod(rot - theta + TWO_PI, TWO_PI);
    float wake = exp(-uSweepFade * angleDiff) * step(r, 0.46);
    float beam = smoothstep(0.03, 0.0, angleDiff) * step(r, 0.46);
    col += vec3(0.05, 0.8, 1.0) * wake * 0.85;
    col += vec3(0.7, 0.95, 1.0) * beam * 1.5;

    // Target blips
    for (int i = 0; i < 8; i++) {
        if (float(i) < uBlipCount) {
            float id = float(i) + 1.0;
            float bR = 0.08 + 0.34 * hash11(id * 17.13);
            float bA = hash11(id * 43.71) * TWO_PI;
            vec2 bPos = vec2(cos(bA), sin(bA)) * bR;
            float d = length(uv - bPos);
            float bDiff = mod(rot - bA + TWO_PI, TWO_PI);
            float flash = exp(-uSweepFade * 1.5 * bDiff) * (1.0 + audioBoost * 3.0);
            float blip = smoothstep(0.018, 0.002, d) * flash;
            col += vec3(0.9, 0.95, 1.0) * blip * 2.2;
            col += vec3(0.1, 0.6, 1.0) * smoothstep(0.045, 0.0, d) * flash * 0.8;
        }
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
