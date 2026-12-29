/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kleinian Schottky circle-inversion limit set with kaleidoscopic N-fold angular sector folding framing a clean pitch-black center logo safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFolds", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int MAX_INV = 18;

vec2 foldKaleido(vec2 uv, float folds, float spin) {
    float r = length(uv);
    float ang = atan(uv.y, uv.x) + spin;
    float sector = TAU / max(folds, 3.0);
    ang = mod(ang, sector);
    ang = abs(ang - 0.5 * sector);
    return vec2(cos(ang), sin(ang)) * r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loopAngle = (TIME / 8.0) * TAU;
    float rScreen = length(uv);
    float safeZone = smoothstep(uCenterGap - 0.02, uCenterGap + 0.045, rScreen);

    float spin = TIME * uSpeed * 0.22 + med * 0.85;
    vec2 z = foldKaleido(uv, floor(uFolds + 0.5), spin) * uScale;

    float circleOff = 1.08 + 0.08 * sin(loopAngle) - 0.12 * bass;
    float rad2 = 0.72 + 0.06 * cos(loopAngle * 2.0) + 0.08 * bass;

    vec2 c1 = vec2(circleOff, 0.0);
    vec2 c2 = vec2(-circleOff * 0.5, circleOff * 0.8660254);

    float scaleAcc = 1.0;
    float minEdge = 1e4;
    float orbitTrap = 1e4;

    for (int i = 0; i < MAX_INV; i++) {
        z.x = abs(z.x);
        z.y = abs(z.y);

        vec2 q1 = z - c1;
        float d1 = max(dot(q1, q1), 1e-5);
        if (d1 < rad2) {
            float k1 = rad2 / d1;
            z = c1 + q1 * k1;
            scaleAcc *= k1;
        } else {
            vec2 q2 = z - c2;
            float d2 = max(dot(q2, q2), 1e-5);
            if (d2 < rad2 * 0.92) {
                float k2 = (rad2 * 0.92) / d2;
                z = c2 + q2 * k2;
                scaleAcc *= k2;
            }
        }

        float arcDist = abs(length(z - c1) - sqrt(rad2)) / max(scaleAcc, 1.0);
        minEdge = min(minEdge, arcDist);
        orbitTrap = min(orbitTrap, abs(z.y) / max(scaleAcc, 1.0));
    }

    float limitDist = min(minEdge, orbitTrap * 1.4);
    float aa = max(fwidth(limitDist), 0.0012);
    float arcLine = 1.0 - smoothstep(uLineWidth * 0.5, uLineWidth * 0.5 + aa * 1.7, limitDist);
    float halo = exp(-limitDist / max(uLineWidth * 2.2, 0.008));

    float pearl = pow(clamp(1.0 - orbitTrap * 18.0, 0.0, 1.0), 3.0) * (0.35 + 1.5 * high);
    float archRing = exp(-abs(rScreen - (uCenterGap + 0.03)) * 55.0);

    vec3 colArc = mix(vec3(0.12, 0.78, 1.0), vec3(0.82, 0.35, 1.0), clamp(rScreen * 1.1, 0.0, 1.0));
    vec3 colCore = vec3(0.95, 0.98, 1.0);

    vec3 col = colArc * (arcLine * 1.2 + halo * 0.55 * uGlow);
    col += colCore * (pearl + archRing * (0.45 + 0.75 * bass));
    col *= safeZone;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
