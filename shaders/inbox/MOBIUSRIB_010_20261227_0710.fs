/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D-projected Mobius strip topological light ribbon with segmented DMX rail chase, traveling pulses, and core+halo bloom.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uRibbonWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.55 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash11Mob(float n) {
    return fract(sin(n * 127.1 + 19.7) * 43758.5453123);
}

float sdSegMob(vec2 p, vec2 a, vec2 b, out float tSeg) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float denom = max(dot(ba, ba), 1e-6);
    tSeg = clamp(dot(pa, ba) / denom, 0.0, 1.0);
    return length(pa - ba * tSeg);
}

vec3 mobius3D(float u, float v, float twistHalf, float rotY, float rotX) {
    float rMaj = 0.52;
    float ca = cos(u * twistHalf);
    float sa = sin(u * twistHalf);
    float ring = rMaj + v * ca;
    vec3 p = vec3(ring * cos(u), ring * sin(u), v * sa);

    float cy = cos(rotY);
    float sy = sin(rotY);
    p.xz = vec2(cy * p.x + sy * p.z, -sy * p.x + cy * p.z);

    float cx = cos(rotX);
    float sx = sin(rotX);
    p.yz = vec2(cx * p.y - sx * p.z, sx * p.y + cx * p.z);
    return p;
}

vec2 projectMob(vec3 p, float scaleVal, out float depthFade) {
    float camZ = 2.35;
    float invZ = 1.0 / max(camZ - p.z, 0.45);
    depthFade = clamp(invZ * 1.95, 0.28, 1.35);
    return p.xy * invZ * 1.85 * scaleVal;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed * 2.0 + 0.5));
    float tAnim = loop8 * speedMul;

    float rotY = tAnim + med * 0.85;
    float rotX = 0.58 + 0.32 * sin(tAnim);
    float twistHalf = (floor(uTwist * 2.0 + 0.5) * 0.5) + 0.25 * sin(tAnim) * 0.0;
    float widthDyn = uRibbonWidth * (1.0 + bass * 0.32);

    vec3 col = vec3(0.0);
    float pxWidth = max(fwidth(uv.x), 0.0022);
    float chaseTick = floor(fract(TIME * 0.125 * speedMul * 2.0) * 28.0) / 28.0;

    const int SAMPLES = 28;
    for (int i = 0; i < SAMPLES; i++) {
        float fi = float(i);
        float u0 = fi * (6.2831853 / float(SAMPLES));
        float u1 = (fi + 1.0) * (6.2831853 / float(SAMPLES));

        float dA0, dA1, dB0, dB1;
        vec2 pA0 = projectMob(mobius3D(u0, widthDyn, twistHalf, rotY, rotX), uScale, dA0);
        vec2 pA1 = projectMob(mobius3D(u1, widthDyn, twistHalf, rotY, rotX), uScale, dA1);
        vec2 pB0 = projectMob(mobius3D(u0, -widthDyn, twistHalf, rotY, rotX), uScale, dB0);
        vec2 pB1 = projectMob(mobius3D(u1, -widthDyn, twistHalf, rotY, rotX), uScale, dB1);

        float tRailA, tRailB, tRib;
        float distA = sdSegMob(uv, pA0, pA1, tRailA);
        float distB = sdSegMob(uv, pB0, pB1, tRailB);
        float distRib = sdSegMob(uv, pA0, pB0, tRib);

        float coreA = exp(-pow(distA / (pxWidth * 2.2), 2.0));
        float haloA = exp(-distA * 38.0) * 0.42;
        float coreB = exp(-pow(distB / (pxWidth * 2.2), 2.0));
        float haloB = exp(-distB * 38.0) * 0.42;
        float coreRib = exp(-pow(distRib / (pxWidth * 1.7), 2.0)) * 0.65;

        float cellHash = hash11Mob(fi);
        float dmxPacket = smoothstep(0.55, 0.98, cos((fi / 28.0 - chaseTick + cellHash * 0.12) * 6.2831853) * 0.5 + 0.5);
        float segMaskA = smoothstep(0.05, 0.25, tRailA) * (1.0 - smoothstep(0.75, 0.95, tRailA));
        float segMaskB = smoothstep(0.05, 0.25, tRailB) * (1.0 - smoothstep(0.75, 0.95, tRailB));

        vec3 railColA = mix(vec3(0.06, 0.84, 1.0), vec3(0.88, 0.96, 1.0), high);
        vec3 railColB = mix(vec3(0.68, 0.22, 1.0), vec3(0.22, 0.92, 0.88), fract(fi / 28.0 + 0.35));

        col += railColA * (coreA * (0.75 + 0.95 * dmxPacket * segMaskA) + haloA) * mix(dA0, dA1, tRailA);
        col += railColB * (coreB * (0.75 + 0.95 * dmxPacket * segMaskB) + haloB) * mix(dB0, dB1, tRailB);
        col += mix(railColA, railColB, tRib) * coreRib * mix(dA0, dB0, tRib) * (0.45 + bass * 0.75);
    }

    col *= uGlow;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);

    gl_FragColor = vec4(col, alpha);
}
