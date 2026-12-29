/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D perspective-projected Mobius strip topological light ribbon with rotating camera matrix, depth-attenuated rails, traveling energy pulses, and vertex hotspots. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uRibbonWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.55 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat3 mobiusCam(float ax, float ay, float az) {
    float cx = cos(ax); float sx = sin(ax);
    float cy = cos(ay); float sy = sin(ay);
    float cz = cos(az); float sz = sin(az);
    mat3 rx = mat3(1.0, 0.0, 0.0, 0.0, cx, -sx, 0.0, sx, cx);
    mat3 ry = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy);
    mat3 rz = mat3(cz, -sz, 0.0, sz, cz, 0.0, 0.0, 0.0, 1.0);
    return rz * ry * rx;
}

vec3 mobiusPoint(float u, float v, float twist, float width) {
    float halfU = 0.5 * u * twist;
    float r = 0.56 + v * width * cos(halfU);
    return vec3(r * cos(u), r * sin(u), v * width * sin(halfU));
}

vec3 projMobius(vec3 p, mat3 cam) {
    vec3 q = cam * p;
    float depth = 2.35 - q.z;
    float invZ = 1.65 / max(depth, 0.4);
    return vec3(q.xy * invZ, depth);
}

float segDistMobius(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv / max(uScale, 0.15);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = clamp(audioMed, 0.0, 1.0) * uAudioGain;
    float high = clamp(audioHigh, 0.0, 1.0) * uAudioGain;

    float loopT = TIME * 0.78539816 * uSpeed;
    mat3 cam = mobiusCam(0.75 + 0.35 * sin(loopT), loopT + 0.45 * med, 0.4 * cos(loopT));

    float twistEff = floor(uTwist + 0.5) * 1.0 + 0.25 * sin(loopT + med * 2.0);
    float widthEff = uRibbonWidth * (1.0 + 0.32 * bass);
    float aa = max(length(fwidth(p)), 0.0025);

    const int SAMPLES = 28;
    float stepU = 6.2831853 / float(SAMPLES);

    vec3 railGlow = vec3(0.0);
    vec3 ribGlow = vec3(0.0);
    vec3 hotspotCol = vec3(0.0);

    vec3 colEdgeA = vec3(0.05, 0.88, 1.00);
    vec3 colEdgeB = vec3(0.95, 0.25, 0.88);
    vec3 colSpine = vec3(0.32, 0.45, 1.00);
    vec3 colHot = vec3(0.92, 0.98, 1.00);

    for (int i = 0; i < SAMPLES; i++) {
        float u0 = float(i) * stepU;
        float u1 = float(i + 1) * stepU;

        vec3 a0 = projMobius(mobiusPoint(u0, -1.0, twistEff, widthEff), cam);
        vec3 a1 = projMobius(mobiusPoint(u1, -1.0, twistEff, widthEff), cam);
        vec3 b0 = projMobius(mobiusPoint(u0, 1.0, twistEff, widthEff), cam);
        vec3 b1 = projMobius(mobiusPoint(u1, 1.0, twistEff, widthEff), cam);
        vec3 m0 = projMobius(mobiusPoint(u0, 0.0, twistEff, widthEff), cam);
        vec3 m1 = projMobius(mobiusPoint(u1, 0.0, twistEff, widthEff), cam);

        float dA = segDistMobius(p, a0.xy, a1.xy);
        float dB = segDistMobius(p, b0.xy, b1.xy);
        float dM = segDistMobius(p, m0.xy, m1.xy);
        float dRib = segDistMobius(p, a0.xy, b0.xy);

        float attA = exp(-max(0.5 * (a0.z + a1.z) - 1.4, 0.0) * 0.55);
        float attB = exp(-max(0.5 * (b0.z + b1.z) - 1.4, 0.0) * 0.55);
        float attM = exp(-max(0.5 * (m0.z + m1.z) - 1.4, 0.0) * 0.55);
        float attR = exp(-max(0.5 * (a0.z + b0.z) - 1.4, 0.0) * 0.55);

        float pulse = 0.45 + 0.55 * sin(u0 * 3.0 - loopT * 4.0);
        float pulseB = pow(pulse, 2.0) * (0.65 + 1.15 * bass);

        float lineA = smoothstep(0.011 + aa, 0.0, dA) + 0.42 * exp(-dA * 52.0);
        float lineB = smoothstep(0.011 + aa, 0.0, dB) + 0.42 * exp(-dB * 52.0);
        float lineM = smoothstep(0.008 + aa, 0.0, dM) + 0.25 * exp(-dM * 64.0);
        float lineR = smoothstep(0.007 + aa, 0.0, dRib) + 0.22 * exp(-dRib * 70.0);

        railGlow += colEdgeA * lineA * attA * (0.6 + pulseB);
        railGlow += colEdgeB * lineB * attB * (0.6 + pulseB + 0.4 * high);
        railGlow += colSpine * lineM * attM * 0.55;
        ribGlow += mix(colEdgeA, colEdgeB, 0.5) * lineR * attR * (0.45 + 0.65 * high);

        float dwell = exp(-length(p - a0.xy) * 46.0) * attA + exp(-length(p - b0.xy) * 46.0) * attB;
        hotspotCol += colHot * dwell * (0.35 + 0.9 * high + 0.5 * pulseB);
    }

    vec3 col = (railGlow * 0.45 + ribGlow * 0.35 + hotspotCol * 0.65) * (0.65 + uGlow * 0.95);
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
