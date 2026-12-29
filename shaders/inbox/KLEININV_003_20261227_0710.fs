/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kleinian Schottky circle-inversion limit set framing a center logo safe zone with 2.5D SDF normals, orbiting light, Fresnel rims, and metallic speculars.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
        { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
        { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
        { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
        { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
        { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
    ]
}*/
const int MAX_INV = 18;

vec2 rotKlein(vec2 p, float a) {
    float c = cos(a);
    float s = sin(a);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

vec3 evalSchottky(vec2 pos, float breath, float twist) {
    vec2 z = pos;
    float scaleAcc = 1.0;
    float minArc = 1e4;
    float orbitColor = 0.0;
    float rad = 0.70710678 * (1.0 + breath * 0.14);
    float radSq = rad * rad;

    for (int i = 0; i < MAX_INV; i++) {
        z = abs(z);
        if (z.x < z.y) {
            z = z.yx;
        }
        vec2 cCenter = vec2(1.0, 1.0) * 0.70710678;
        vec2 q = z - cCenter;
        float qDot = max(dot(q, q), 1e-5);
        float arcD = abs(sqrt(qDot) - rad) / max(scaleAcc, 1e-4);
        minArc = min(minArc, arcD);

        if (qDot < radSq) {
            float invFactor = radSq / qDot;
            z = cCenter + q * invFactor;
            scaleAcc *= invFactor;
            orbitColor += 1.0 / float(i + 2);
        } else {
            z = rotKlein(z, twist * 0.08);
        }
    }
    float heightVal = exp(-minArc * 28.0);
    return vec3(minArc, heightVal, orbitColor);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopAngle = TIME * 0.78539816;
    float motionT = TIME * uSpeed;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float gap = max(uCenterGap, 0.35);
    float rDist = length(uv);
    float safeMask = smoothstep(gap - 0.03, gap + 0.07, rDist);

    vec2 p = rotKlein(uv * uScale, motionT * 0.35 + med * 0.5 + 0.2 * sin(loopAngle));
    float breath = 0.25 * sin(loopAngle * 2.0) + bass * 0.45;
    float twist = sin(loopAngle + motionT * 0.5) + med * 0.6;

    vec3 kRes = evalSchottky(p, breath, twist);
    float eps = 0.0035;
    float hx = evalSchottky(p + vec2(eps, 0.0), breath, twist).y;
    float hy = evalSchottky(p + vec2(0.0, eps), breath, twist).y;

    vec3 nrm = normalize(vec3((kRes.y - hx) * 24.0, (kRes.y - hy) * 24.0, 1.0));
    vec3 viewDir = normalize(vec3(-uv * 0.3, 1.0));
    vec3 lightPos = vec3(cos(loopAngle + motionT * 0.5) * 1.2, sin(loopAngle + motionT * 0.5) * 1.2, 1.1);
    vec3 lightDir = normalize(lightPos - vec3(uv, kRes.y * 0.15));
    vec3 halfVec = normalize(lightDir + viewDir);

    float diff = max(dot(nrm, lightDir), 0.0);
    float spec = pow(max(dot(nrm, halfVec), 0.0), 40.0);
    float fresnel = pow(1.0 - max(dot(nrm, viewDir), 0.0), 2.8);

    float fw = max(fwidth(kRes.x), 1e-4);
    float arcMask = 1.0 - smoothstep(uLineWidth * 0.35, uLineWidth + fw * 1.6, kRes.x);
    float halo = exp(-kRes.x / max(uLineWidth * 2.2, 0.01));

    vec3 colA = vec3(0.14, 0.45, 1.0);
    vec3 colB = vec3(0.25, 0.95, 0.92);
    vec3 pearl = vec3(0.95, 0.85, 1.0);

    vec3 arcTint = mix(colA, colB, clamp(kRes.z * 0.9, 0.0, 1.0));
    arcTint = mix(arcTint, pearl, clamp(spec + high * 0.7, 0.0, 1.0));

    vec3 col = arcTint * (arcMask * (0.7 + diff * 0.85) + halo * 0.35 * uGlow);
    col += vec3(0.55, 0.92, 1.0) * fresnel * (arcMask + halo * 0.4);
    col += pearl * spec * (arcMask * 1.2 + high * 0.9);
    col *= safeMask * (0.55 + uGlow * 0.65);
    col *= smoothstep(1.38, 0.45, rDist);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
