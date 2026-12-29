/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular drumhead Bessel cymatic standing-wave nodal rings around a center logo safe zone with 2.5D SDF normals, orbiting light, Fresnel rims, and metallic speculars.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
        { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
        { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
        { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
        { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
        { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
    ]
}*/
const int MODES = 5;

float besselAsymp(float n, float x) {
    float safeX = max(x, 0.35);
    float env = sqrt(0.63661977 / safeX);
    float core = pow(clamp(x * 0.22, 0.0, 1.0), min(n * 0.45, 2.5));
    return env * core * cos(x - n * 1.5707963 - 0.78539816);
}

float evalCymatic(vec2 pos, float loopPhase, float motionT, float bass, float med) {
    float r = length(pos);
    float theta = atan(pos.y, pos.x);
    float waveSum = 0.0;
    float radialK = uRadialFreq * (1.0 + bass * 0.22);

    for (int i = 0; i < MODES; i++) {
        float fi = float(i);
        float n = floor(uAngularOrder + 0.5) + fi * 2.0;
        float k = radialK * (0.72 + fi * 0.16);
        float phi = loopPhase * (1.0 + mod(fi, 2.0)) + motionT * (0.6 - fi * 0.12) + med * (0.8 + fi * 0.25);
        float amp = 1.0 / (1.0 + fi * 0.45);
        waveSum += amp * besselAsymp(n, k * r) * cos(n * theta + phi);
    }
    return waveSum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopPhase = TIME * 0.78539816;
    float motionT = TIME * uSpeed;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float gap = max(uCenterGap, 0.35);
    float r = length(uv);
    float safeMask = smoothstep(gap - 0.03, gap + 0.07, r) * smoothstep(1.05, 0.72, r);

    float val = evalCymatic(uv, loopPhase, motionT, bass, med);
    float eps = 0.003;
    float vx = evalCymatic(uv + vec2(eps, 0.0), loopPhase, motionT, bass, med);
    float vy = evalCymatic(uv + vec2(0.0, eps), loopPhase, motionT, bass, med);

    vec3 nrm = normalize(vec3((val - vx) * 18.0, (val - vy) * 18.0, 1.0));
    vec3 viewDir = normalize(vec3(-uv * 0.25, 1.0));
    vec3 lightPos = vec3(cos(loopPhase + motionT * 0.5) * 1.15, sin(loopPhase + motionT * 0.5) * 1.15, 0.95);
    vec3 lightDir = normalize(lightPos - vec3(uv, abs(val) * 0.15));
    vec3 halfVec = normalize(lightDir + viewDir);

    float diff = max(dot(nrm, lightDir), 0.0);
    float spec = pow(max(dot(nrm, halfVec), 0.0), 46.0);
    float fresnel = pow(1.0 - max(dot(nrm, viewDir), 0.0), 3.0);

    float grad = max(fwidth(val), 1e-4);
    float nodalCore = exp(-abs(val) / (grad * 2.2 + 0.012));
    float overtone = exp(-abs(val * 2.0) / (grad * 4.0 + 0.03)) * (0.35 + high * 1.2);

    vec3 goldTone = vec3(1.0, 0.72, 0.28);
    vec3 aquaTone = vec3(0.15, 0.90, 0.98);
    vec3 whiteTone = vec3(1.0, 0.98, 0.95);

    vec3 filamentTint = mix(aquaTone, goldTone, 0.5 + 0.5 * sin(r * 10.0 - loopPhase * 2.0));
    vec3 col = filamentTint * (nodalCore * (0.65 + diff * 0.9) + overtone * 0.5);
    col += vec3(0.45, 0.92, 1.0) * fresnel * (nodalCore + 0.25 * overtone);
    col += whiteTone * spec * (nodalCore * 1.25 + high * 0.75);
    col *= safeMask * (0.45 + uGlow * 0.75);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
