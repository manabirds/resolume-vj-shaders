/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Golden-ratio Fibonacci phyllotaxis spiral diamond nodes with bilateral mirror architectural stepped arches and vertical edge-sweep pulses",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.45, "MIN": 0.6, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 21.0, "MIN": 5.0, "MAX": 55.0 },
    { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 34.0, "MIN": 8.0, "MAX": 89.0 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.05, "MAX": 0.55 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loopAngle = (TIME / 8.0) * TAU;
    float tShift = TIME * uSpeed * 1.4 + sin(loopAngle) * 0.6;

    vec2 p = uv * uScale;
    float r = length(uv);
    float logR = log(max(length(p), 1e-3));
    float theta = atan(p.y, p.x);

    float armA = floor(uArmA + 0.5);
    float armB = floor(uArmB + 0.5);

    // Counter-rotating logarithmic Fibonacci spiral waves
    float waveCW = sin(armA * theta + armB * logR - tShift);
    float waveCCW = sin(armB * theta - armA * logR + tShift * 0.85 + midBand * 1.6);

    float diamondField = abs(waveCW) + abs(waveCCW);
    float aa = max(fwidth(diamondField), 0.005);
    float thresh = clamp(uNodeSize, 0.1, 0.9) * 0.72;

    float nodeCore = 1.0 - smoothstep(thresh, thresh + aa * 1.8, diamondField);
    float nodeHalo = exp(-diamondField * (4.2 - 1.5 * uGlow));
    float centerCut = smoothstep(uCenterGap - 0.02, uCenterGap + 0.04, r);

    // Bilateral mirror architectural stepped arches & vertical edge-sweep pulses
    vec2 mirrorUV = vec2(abs(uv.x), uv.y);
    float archBase = max(mirrorUV.x * 0.88, abs(mirrorUV.y) * 0.95);
    float stepArch = floor(archBase * 12.0) / 12.0;
    float archDist = abs(archBase - clamp(stepArch, 0.42, 0.82));
    float aaArch = max(fwidth(archDist), 0.0015);
    float archLine = (1.0 - smoothstep(0.004, 0.004 + aaArch * 1.5, archDist)) * smoothstep(0.42, 0.52, archBase);

    float edgeSweep = pow(0.5 + 0.5 * sin(mirrorUV.y * 8.0 - TIME * uSpeed * 3.0 + loopAngle), 6.0);
    float archEnergy = archLine * (0.28 + 0.85 * edgeSweep * (0.5 + highBand));

    float radialMix = clamp((r - uCenterGap) / 0.65, 0.0, 1.0);
    vec3 colIce = vec3(0.92, 0.98, 1.0);
    vec3 colCyan = vec3(0.10, 0.85, 1.0);
    vec3 colAqua = vec3(0.18, 0.94, 0.78);
    vec3 colViolet = vec3(0.46, 0.22, 0.96);

    vec3 spiralHue = mix(colIce, colCyan, smoothstep(0.0, 0.35, radialMix));
    spiralHue = mix(spiralHue, colAqua, smoothstep(0.25, 0.65, radialMix));
    spiralHue = mix(spiralHue, colViolet, smoothstep(0.55, 1.0, radialMix));

    float beatPulse = 0.75 + 1.35 * lowBand;
    vec3 col = spiralHue * (nodeCore * 1.15 + nodeHalo * 0.55 * uGlow) * beatPulse * centerCut;
    col += mix(colCyan, colIce, edgeSweep) * archEnergy * (0.65 + 0.55 * uGlow);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
