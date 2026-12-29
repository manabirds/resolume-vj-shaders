/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer4 / Background] Deep underwater dual-layer optical caustic light network with 2.5D SDF normals, orbiting light, Fresnel speculars, volumetric fog, and RGB prism dispersion.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
        { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
        { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8 },
        { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
        { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
        { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
    ]
}*/
const int WAVES = 7;

float causticRidge(vec2 p, float t, float drift) {
    float sum = 0.0;
    vec2 q = p;
    for (int i = 0; i < WAVES; i++) {
        float ang = float(i) * 0.8975979 + drift * 0.35;
        vec2 dir = vec2(cos(ang), sin(ang));
        float phaseWave = dot(q, dir) + t * (0.85 + float(i) * 0.14);
        sum += sin(phaseWave) * cos(phaseWave * 0.5 + float(i));
        q = vec2(q.x * 0.82 - q.y * 0.57, q.x * 0.57 + q.y * 0.82) * 1.06;
    }
    return sum / float(WAVES);
}

float evalDualCaustics(vec2 uv, float t, float drift, float bass) {
    float zNear = 1.25 - uv.y * 0.42;
    float zFar = 1.85 - uv.y * 0.32;
    vec2 pNear = vec2(uv.x, uv.y + 0.15) / max(zNear, 0.25) * uScale;
    vec2 pFar = vec2(uv.x * 1.15, uv.y - 0.1) / max(zFar, 0.25) * (uScale * 1.35);

    float r1 = causticRidge(pNear, t, drift);
    float r2 = causticRidge(pFar + vec2(1.7, -0.9), t * 0.82, -drift);
    float c1 = pow(1.0 / (abs(r1) + 0.04), uFocus) * 0.08;
    float c2 = pow(1.0 / (abs(r2) + 0.05), uFocus * 0.9) * 0.06;
    return (c1 + c2 * 0.72) * (1.0 + bass * 0.65);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopPhase = TIME * 0.78539816;
    float t = TIME * uSpeed + sin(loopPhase) * 0.35;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float drift = sin(loopPhase) * 0.4 + med * 0.9;
    float disp = uDispersion * (1.0 + high * 1.6);
    vec2 dispDir = normalize(uv + vec2(0.001, 0.002));

    float chR = evalDualCaustics(uv + dispDir * disp, t, drift, bass);
    float chG = evalDualCaustics(uv, t, drift, bass);
    float chB = evalDualCaustics(uv - dispDir * disp, t, drift, bass);

    float eps = 0.004;
    float hx = evalDualCaustics(uv + vec2(eps, 0.0), t, drift, bass);
    float hy = evalDualCaustics(uv + vec2(0.0, eps), t, drift, bass);

    vec3 nrm = normalize(vec3((chG - hx) * 14.0, (chG - hy) * 14.0, 1.0));
    vec3 viewDir = normalize(vec3(-uv * 0.3, 1.0));
    vec3 lightPos = vec3(cos(loopPhase) * 1.1, 0.95 + sin(loopPhase) * 0.25, 1.2);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    vec3 halfVec = normalize(lightDir + viewDir);

    float diff = max(dot(nrm, lightDir), 0.0);
    float spec = pow(max(dot(nrm, halfVec), 0.0), 52.0);
    float fresnel = pow(1.0 - max(dot(nrm, viewDir), 0.0), 3.0);

    vec3 abyss = vec3(0.015, 0.055, 0.14);
    vec3 midOcean = vec3(0.04, 0.26, 0.48);
    vec3 causticCyan = vec3(0.28, 0.92, 1.0);
    vec3 prism = vec3(chR, chG, chB) * causticCyan * (0.7 + diff * 0.8 + uGlow * 0.55);

    float depthFog = clamp(0.65 - uv.y * 0.48, 0.0, 1.0);
    vec3 col = mix(midOcean, abyss, depthFog);
    col += prism * (1.0 - depthFog * 0.35);
    col += vec3(0.45, 0.95, 1.0) * fresnel * (0.2 + chG * 0.65);
    col += vec3(1.0, 0.97, 0.9) * spec * (0.45 + high * 0.9);

    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
