/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "ECLIPSE test shader - Black hole accretion disk and corona flare (Layer 3)",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

float valNoise2D(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    float a = hash21(i);
    float b = hash21(i + vec2(1.0, 0.0));
    float c = hash21(i + vec2(0.0, 1.0));
    float d = hash21(i + vec2(1.0, 1.0));
    return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
    for (int i = 0; i < 4; i++) {
        v += a * valNoise2D(p);
        p = rot * p * 2.05;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * TAU;
    vec2 tCircle = vec2(cos(t), sin(t));

    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float effRadius = uRadius + audioKick * 0.04;

    // Event horizon pure black core mask
    float coreMask = smoothstep(effRadius, effRadius + 0.02, r);

    // Gravitational lensing swirl offset & polar FBM filaments
    float swirlAngle = theta + uSwirl / max(r, 0.05) - t;
    vec2 polarCoord = vec2(cos(swirlAngle), sin(swirlAngle)) * (2.5 + r * 4.0) + tCircle * 1.2;
    float n1 = fbm(polarCoord);
    float n2 = fbm(polarCoord * 2.2 - tCircle * 0.8 + n1 * 1.5);
    float filaments = pow(clamp(n2 * 1.35, 0.0, 1.0), 2.2);

    // Corona exponential falloff
    float corona = exp(-abs(r - effRadius) * (uCorona * (1.0 - audioKick * 0.35)));
    float rimRing = exp(-abs(r - (effRadius + 0.015)) * 45.0);

    // Cyan, gold, and white plasma emission
    vec3 colCyan = vec3(0.1, 0.85, 1.0);
    vec3 colGold = vec3(1.0, 0.68, 0.18);
    vec3 colWhite = vec3(1.0, 0.98, 0.94);

    vec3 plasma = mix(colCyan, colGold, clamp(n1 * 1.4, 0.0, 1.0));
    plasma = mix(plasma, colWhite, clamp(rimRing * 0.85 + filaments * 0.45, 0.0, 1.0));

    float intensity = corona * (0.35 + 1.4 * filaments + audioKick * 0.8) + rimRing * (0.9 + audioKick * 0.6);
    vec3 col = plasma * intensity * coreMask;

    // Dark-floor clipping to prevent dark noise float
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = clamp(col, 0.0, 1.0);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
