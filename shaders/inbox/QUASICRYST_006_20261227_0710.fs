/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 12-fold dodecagonal quasicrystal interference mesh with hyperbolic circle-inversion geodesic arcs and diffraction lattice nodes",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

vec2 poincareInvert(vec2 p, float horizon) {
    float dd = max(dot(p, p), 0.001);
    float invWeight = smoothstep(horizon * 0.5, horizon * 1.4, dd);
    vec2 folded = p * (horizon / dd);
    return mix(p, folded, invWeight * 0.78);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float cyc = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float bass = (audioBass > 0.0001) ? pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain : 0.0;
    float mid = (audioMed > 0.0001) ? pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain : 0.0;
    float high = (audioHigh > 0.0001) ? pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain : 0.0;

    vec2 p = poincareInvert(uv, 0.72) * (uScale * (1.0 - 0.14 * bass));
    float phason = uPhasonShift * (0.7 + 0.6 * sin(cyc)) + mid * 1.5707963;

    const int N_WAVES = 6;
    float sumCos = 0.0;
    float sumSin = 0.0;
    for (int k = 0; k < N_WAVES; k++) {
        float ang = float(k) * 0.5235987756 + cyc * 0.125;
        vec2 dir = vec2(cos(ang), sin(ang));
        float arg = dot(p, dir) * 3.14159265 + phason * (mod(float(k), 2.0) * 2.0 - 1.0) + cyc;
        sumCos += cos(arg);
        sumSin += sin(arg);
    }

    float normCos = sumCos / 6.0;
    float normSin = sumSin / 6.0;
    float fwC = max(fwidth(normCos), 0.001);
    float fwS = max(fwidth(normSin), 0.001);

    float ridgePrimary = 1.0 - smoothstep(0.0, fwC * 1.75 + 0.025, abs(normCos));
    float ridgeDual = 1.0 - smoothstep(0.0, fwS * 1.85 + 0.022, abs(normSin - 0.25));

    float peakVal = sqrt(normCos * normCos + normSin * normSin);
    float diffNode = pow(clamp(peakVal * 1.08, 0.0, 1.0), 9.0) * uNodeGain * (0.7 + 1.4 * high);

    float horizonDist = abs(length(uv) - 0.72);
    float shimmer = exp(-horizonDist * 45.0) * (0.45 + 0.55 * sin(atan(uv.y, uv.x) * 12.0 + cyc * 4.0));

    vec3 primaryCol = vec3(1.1, 0.72, 0.22) * ridgePrimary * (0.65 + uGlow * 0.75);
    vec3 dualCol = vec3(0.18, 0.92, 1.15) * ridgeDual * (0.5 + uGlow * 0.65);
    vec3 nodeCol = vec3(0.92, 0.85, 1.25) * diffNode;
    vec3 periCol = vec3(0.28, 0.85, 1.05) * shimmer * (0.45 + high * 0.85);

    vec3 col = primaryCol + dualCol + nodeCol + periCol;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
