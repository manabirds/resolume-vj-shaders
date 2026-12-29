/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kleinian Schottky circle-inversion limit set framing a clean pitch-black center logo safe zone with 3D perspective geodesic rails.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCamTilt", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float sdSegK(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

mat3 rot3K(float yaw, float tilt) {
    float cy = cos(yaw);
    float sy = sin(yaw);
    float ct = cos(tilt);
    float st = sin(tilt);
    return mat3(
        cy, 0.0, -sy,
        sy * st, ct, cy * st,
        sy * ct, -st, cy * ct
    );
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid  = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float t8 = TIME * (6.28318530718 / 8.0);
    float twist = t8 + TIME * uSpeed * 0.25 + mid * 0.85;
    float ct = cos(twist);
    float st = sin(twist);
    vec2 q = mat2(ct, -st, st, ct) * (uv * uScale);

    float cOff = 0.74 + 0.04 * sin(t8) - bass * 0.05;
    float rInv = 0.62 + 0.05 * cos(t8) + bass * 0.06;
    float r2 = rInv * rInv;

    const int MAX_INV = 18;
    float scaleAcc = 1.0;
    float invCount = 0.0;

    for (int i = 0; i < MAX_INV; i++) {
        vec2 cCenter = vec2(sign(q.x + 1e-5), sign(q.y + 1e-5)) * cOff;
        vec2 diff = q - cCenter;
        float d2 = max(dot(diff, diff), 1e-5);
        if (d2 < r2) {
            float factor = r2 / d2;
            q = cCenter + diff * factor;
            scaleAcc *= factor;
            invCount += 1.0;
        } else {
            q = abs(q);
        }
    }

    float dArc = abs(length(q) - 0.88) / max(scaleAcc, 1e-4);
    float fw = max(fwidth(dArc), 1e-4);
    float arcCore = 1.0 - smoothstep(0.0, uLineWidth + 1.8 * fw, dArc);
    float arcHalo = exp(-dArc / max(uLineWidth * 2.5, 0.015)) * 0.55;

    mat3 cam = rot3K(t8 * 0.5 + mid * 0.7, uCamTilt * 0.65 * sin(t8));
    float wireGlow = 0.0;
    float cuspGlow = 0.0;
    const int N_RAILS = 8;
    for (int j = 0; j < N_RAILS; j++) {
        float a0 = float(j) * (6.28318530718 / 8.0) + t8 * 0.25;
        float a1 = a0 + (6.28318530718 / 8.0);
        float rad = uCenterGap + 0.24 + 0.05 * sin(a0 * 2.0 + t8);
        vec3 p0 = cam * vec3(cos(a0) * rad, sin(a0) * rad, 0.18 * sin(a0 * 3.0 + t8));
        vec3 p1 = cam * vec3(cos(a1) * rad, sin(a1) * rad, 0.18 * sin(a1 * 3.0 + t8));

        float z0 = max(2.4 - p0.z, 0.45);
        float z1 = max(2.4 - p1.z, 0.45);
        vec2 s0 = p0.xy * (2.2 / z0);
        vec2 s1 = p1.xy * (2.2 / z1);

        float dSeg = sdSegK(uv, s0, s1);
        float sfw = max(fwidth(dSeg), 1e-4);
        wireGlow += ((1.0 - smoothstep(0.0, 2.2 * sfw, dSeg)) * 0.65 + exp(-dSeg * 36.0) * 0.25) / (0.5 * (z0 + z1));
        cuspGlow += exp(-length(uv - s0) * 34.0) / z0;
    }

    float rUV = length(uv);
    float safeMask = smoothstep(uCenterGap, uCenterGap + 0.13, rUV);

    float depthMix = clamp(invCount / 12.0, 0.0, 1.0);
    vec3 arcCol = mix(vec3(0.18, 0.85, 1.0), vec3(0.85, 0.35, 1.0), depthMix);
    float shimmer = 1.0 + high * 1.65;

    vec3 col = arcCol * (arcCore * 1.15 + arcHalo) * uGlow * shimmer;
    col += vec3(0.55, 0.92, 1.0) * wireGlow * 0.65 * uGlow;
    col += vec3(1.0, 0.92, 0.82) * cuspGlow * (0.65 + high * 1.2) * uGlow;
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
