/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Acoustic cavitation sonoluminescence with hyperbolic shockwave folding, geodesic bubble-wall Fresnel refraction, and incandescent plasma core",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float polarHash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float polarNoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    float a = polarHash(i);
    float b = polarHash(i + vec2(1.0, 0.0));
    float c = polarHash(i + vec2(0.0, 1.0));
    float d = polarHash(i + vec2(1.0, 1.0));
    return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float plasmaFbm(float ang, float rad, float t) {
    const int OCT = 4;
    float sum = 0.0;
    float amp = 0.55;
    float freq = 3.0;
    for (int i = 0; i < OCT; i++) {
        vec2 np = vec2(cos(ang * freq + t), sin(ang * freq - t)) + vec2(rad * freq * 0.65, t * 0.35);
        sum += amp * polarNoise(np * 2.5);
        freq *= 2.05;
        amp *= 0.5;
    }
    return sum;
}

vec2 cavHyperbolicFold(vec2 p, float r0) {
    float dd = max(dot(p, p), 0.001);
    vec2 inv = p * (r0 * r0 / dd);
    return mix(p, inv, smoothstep(0.35, 1.15, dd));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale;
    float cyc = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float bass = (audioBass > 0.0001) ? pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain : 0.0;
    float mid = (audioMed > 0.0001) ? pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain : 0.0;
    float high = (audioHigh > 0.0001) ? pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain : 0.0;

    vec2 q = cavHyperbolicFold(p, 0.58);
    float r = length(p);
    float rq = length(q);
    float theta = atan(p.y, p.x);

    float collapseCycle = 0.5 + 0.5 * sin(cyc * 2.0);
    float bubbleR = mix(0.28, 0.14, collapseCycle) + bass * 0.08;
    float coreFlash = pow(max(collapseCycle, 0.0001), 3.0) * (0.85 + bass * 1.4);

    float tendrils = plasmaFbm(theta, r, cyc * 1.5);
    float starRays = pow(max(0.5 + 0.5 * cos(theta * 8.0 + tendrils * 4.5 - cyc * 2.0), 0.0001), 5.0);
    float corona = exp(-r * (14.0 - 5.0 * coreFlash)) * (0.6 + tendrils * 1.2 + high * 1.3);
    float plasmaCore = (exp(-r * 26.0) * 1.8 + corona * (0.55 + starRays * 0.85)) * uPlasmaGain * (0.7 + coreFlash);

    float shockWave = sin(rq * uShockFreq - cyc * 4.0 + mid * 3.5 + tendrils * 1.2);
    vec3 shockRgb = vec3(
        sin(rq * uShockFreq - cyc * 4.0 - 0.22 + mid * 3.5),
        shockWave,
        sin(rq * uShockFreq - cyc * 4.0 + 0.22 + mid * 3.5)
    );
    vec3 shockHalo = pow(max(0.5 + 0.5 * shockRgb, vec3(0.0001)), vec3(6.0)) * exp(-abs(r - 0.42) * 2.8);

    float wallDist = abs(r - bubbleR);
    float fresnelRim = exp(-wallDist * 42.0) * (0.5 + 0.5 * pow(max(abs(sin(theta * 3.0 + cyc)), 0.0001), 2.0));
    float geodesicRing = exp(-abs(length(q) - 0.62) * 34.0) * (0.35 + 0.65 * (0.5 + 0.5 * sin(theta * 12.0 + cyc * 3.0)));

    vec3 chamberBg = vec3(0.012, 0.025, 0.055) * (1.0 - smoothstep(0.1, 1.1, r));
    vec3 coreCol = mix(vec3(0.25, 0.68, 1.25), vec3(1.15, 0.96, 0.88), clamp(plasmaCore * 0.65, 0.0, 1.0)) * plasmaCore;
    vec3 rimCol = vec3(0.32, 0.88, 1.2) * fresnelRim * (0.8 + uGlow * 0.7);
    vec3 haloCol = shockHalo * vec3(0.35, 0.78, 1.15) * (0.65 + uGlow * 0.75 + high * 0.4);
    vec3 periCol = vec3(0.45, 0.65, 1.1) * geodesicRing * (0.4 + high * 0.8);

    vec3 col = chamberBg + coreCol + rimCol + haloCol + periCol;
    col = (1.0 - exp(-col * 1.3));

    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
