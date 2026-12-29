/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Analytical Golden-Ratio Fibonacci Phyllotaxis Spiral Diamond Nodes with Polar Spiral Interference [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0, "LABEL": "Spiral Speed" },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 5.0, "LABEL": "Spiral Scale" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5, "LABEL": "Glow Intensity" },
    { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 21.0, "MIN": 5.0, "MAX": 55.0, "LABEL": "Spiral Arms A" },
    { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 34.0, "MIN": 8.0, "MAX": 89.0, "LABEL": "Spiral Arms B" },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.05, "MAX": 0.6, "LABEL": "Diamond Size" },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.0, "MAX": 0.5, "LABEL": "Center Dot Gap" },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio Low" },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio Mid" },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio High" },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true, "LABEL": "Layer3 Alpha" }
  ]
}*/
float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float low = shapedFft(max(uAudioLow, audioBass));
    float mid = shapedFft(max(uAudioMid, audioMed));
    float high = shapedFft(max(uAudioHigh, audioHigh));

    float r = length(uv);
    float centerMask = smoothstep(uCenterGap, uCenterGap + 0.04, r);
    if (centerMask <= 0.001) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, uAlphaMode ? 0.0 : 1.0);
        return;
    }

    float theta = atan(uv.y, uv.x + 1e-6);
    float beatRipple = 0.035 * low * sin(18.0 * r - loopT * 2.0);
    float logR = log(max((r + beatRipple) * uScale, 1e-3));

    float armACount = floor(uArmA + 0.5);
    float armBCount = floor(uArmB + 0.5);
    float tFlow = loopT * floor(uSpeed * 2.0 + 0.5);

    float waveA = sin(armACount * theta + armBCount * logR + tFlow + 0.6 * mid);
    float waveB = sin(armBCount * theta - armACount * logR - tFlow * 0.5 - 0.4 * mid);

    float diamondMetric = 0.5 * (abs(waveA) + abs(waveB));
    float aa = max(fwidth(diamondMetric), 1e-4);

    float nodeCore = 1.0 - smoothstep(uNodeSize * 0.45, uNodeSize + aa * 1.6, diamondMetric);
    float nodeAura = exp(-diamondMetric / max(uNodeSize * 0.85, 0.04)) * (0.75 + 0.85 * low);
    float filamentTrace = exp(-abs(waveA * waveB) * 6.0) * (0.35 + 0.75 * high);

    float radialT = clamp((r - uCenterGap) / 0.65, 0.0, 1.0);
    vec3 colIce = vec3(0.92, 0.98, 1.00);
    vec3 colCyan = vec3(0.10, 0.88, 0.98);
    vec3 colAqua = vec3(0.16, 0.95, 0.74);
    vec3 colViolet = vec3(0.45, 0.16, 0.88);

    vec3 armGrad = mix(colIce, colCyan, smoothstep(0.0, 0.35, radialT));
    armGrad = mix(armGrad, colAqua, smoothstep(0.28, 0.68, radialT));
    armGrad = mix(armGrad, colViolet, smoothstep(0.62, 1.0, radialT));

    vec3 col = armGrad * (nodeAura * uGlow + filamentTrace * 0.55) + colIce * nodeCore * (0.85 + 0.5 * low);
    col *= centerMask * smoothstep(0.98, 0.52, r);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
