/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 12-fold dodecagonal quasicrystal interference mesh and diffraction nodes with dual-layer Z-parallax planes, 3-wavelength RGB chromatic dispersion, and soft depth fog",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const float PHI = 1.61803398875;
const int N_WAVES = 6;

vec3 evalQuasicrystalPlane(vec2 p, float phason, float latticeBreath, float dispSpread) {
    float sumC = 0.0;
    float sumR = 0.0;
    float sumB = 0.0;
    float minRidge = 10.0;

    for (int i = 0; i < N_WAVES; i++) {
        float fi = float(i);
        float angle = fi * (PI / 6.0);
        vec2 dir = vec2(cos(angle), sin(angle));
        float phaseShift = phason * (0.6 + 0.4 * sin(fi * 1.7 + phason)) + fi * 0.52359877;

        float proj = dot(p, dir) * latticeBreath;
        float wC = cos(proj + phaseShift);
        float wR = cos(proj * (1.0 + dispSpread) + phaseShift);
        float wB = cos(proj * (1.0 - dispSpread) + phaseShift);

        sumC += wC;
        sumR += wR;
        sumB += wB;

        float ridge = abs(wC);
        minRidge = min(minRidge, ridge);
    }

    float normSum = sumC / 6.0;
    float aaSum = max(fwidth(normSum), 0.004);
    float dualMesh = 1.0 - smoothstep(0.01, 0.01 + aaSum * 1.8, abs(normSum));

    float aaRidge = max(fwidth(minRidge), 0.004);
    float fineGrid = 1.0 - smoothstep(0.02, 0.02 + aaRidge * 1.5, minRidge);

    float peak = clamp(abs(sumC) / 6.0, 0.0, 1.0);
    float nodePeak = pow(peak, 6.0);

    vec3 dispMesh = vec3(
        1.0 - smoothstep(0.015, 0.015 + aaSum * 2.0, abs(sumR / 6.0)),
        dualMesh,
        1.0 - smoothstep(0.015, 0.015 + aaSum * 2.0, abs(sumB / 6.0))
    );

    return vec3(
        max(dispMesh.r, fineGrid * 0.45),
        max(dispMesh.g, fineGrid * 0.55) + nodePeak * 1.35,
        max(dispMesh.b, fineGrid * 0.65) + nodePeak * 1.6
    ) + vec3(nodePeak) * 0.9;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loopAngle = (TIME / 8.0) * TAU;
    float rotA = loopAngle * 0.25 + TIME * uSpeed * 0.12;
    mat2 camRot = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));

    float breath = 1.0 + 0.08 * sin(loopAngle) + 0.16 * bass;
    float phason = uPhasonShift * PI + TIME * uSpeed * 1.4 + med * 2.2;
    float dispSpread = 0.012 + 0.016 * high;

    vec2 parallax = vec2(cos(loopAngle), sin(loopAngle)) * 0.06;
    vec2 pFront = (uv * camRot + parallax * 0.35) * uScale * TAU * 0.32;
    vec2 pBack = ((uv * PHI - parallax * 1.1) * camRot) * uScale * TAU * 0.24;

    vec3 layerFront = evalQuasicrystalPlane(pFront, phason, breath, dispSpread);
    vec3 layerBack = evalQuasicrystalPlane(pBack, -phason * 0.72, breath * 0.96, dispSpread * 1.6);

    float radial = length(uv);
    float fogFront = exp(-radial * 0.45);
    float fogBack = exp(-1.15 - radial * 0.85);

    vec3 palA = mix(vec3(0.08, 0.72, 1.0), vec3(0.82, 0.96, 1.0), clamp(layerFront.g, 0.0, 1.0));
    vec3 palB = mix(vec3(0.22, 0.25, 0.95), vec3(0.95, 0.35, 0.88), clamp(layerBack.b, 0.0, 1.0));

    vec3 col = layerFront * palA * fogFront * (0.75 + 0.85 * uGlow);
    col += layerBack * palB * fogBack * (0.55 + 0.65 * uGlow);

    float starField = pow(clamp(dot(layerFront, layerBack) * 0.45, 0.0, 1.0), 2.2);
    col += vec3(0.75, 0.95, 1.0) * starField * uNodeGain * (0.85 + 1.8 * high);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
