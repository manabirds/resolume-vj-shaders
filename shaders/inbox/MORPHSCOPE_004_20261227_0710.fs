/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "CRT vector oscilloscope ring morphing circle to N-point star with dual Z-parallax planes, RGB chromatic dispersion, and center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int ECHOES = 5;

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    float a = 2.51;
    float b = 0.03;
    float c = 2.43;
    float d = 0.59;
    float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

float starCirclePolarSDF(vec2 p, float baseRad, float nPts, float morphAmt, float rotAng) {
    float r = length(p);
    float theta = atan(p.y, p.x) + rotAng;
    float sector = TAU / max(nPts, 3.0);
    float localA = mod(theta + sector * 0.5, sector) - sector * 0.5;
    float starMod = cos(localA * (nPts * 0.5));
    float targetRad = baseRad * mix(1.0, 0.72 + 0.44 * pow(max(abs(starMod), 0.0), 0.65), morphAmt);
    return abs(r - targetRad);
}

float phosphorLine(float d, float widthBase) {
    float aa = max(fwidth(d), 0.002);
    return smoothstep(widthBase + aa, 0.001, d) + exp(-d * 54.0) * 0.45;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = shapedFft(audioBass) * uAudioGain;
    float mid = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float safeGap = clamp(uCenterGap, 0.35, 0.80);
    float rad = length(uv);
    float centerMask = smoothstep(safeGap - 0.02, safeGap + 0.05, rad);

    float cyc = TIME * (TAU / 8.0);
    float nPts = floor(uPoints + 0.5);
    float morphEnv = clamp(uMorph + 0.25 * sin(cyc) + bass * 0.45 - mid * 0.2, 0.0, 1.0);

    vec3 amber = vec3(1.0, 0.702, 0.278);
    vec3 cyan = vec3(0.133, 0.827, 0.933);
    vec3 col = vec3(0.0);

    for (int zLayer = 0; zLayer < 2; zLayer++) {
        float zDepth = (zLayer == 0) ? 1.0 : 1.32;
        float depthFog = exp(-(zDepth - 1.0) * 1.4);
        vec2 pLayer = uv * zDepth + vec2(0.018 * sin(cyc), 0.014 * cos(cyc)) * float(zLayer);

        for (int e = 0; e < ECHOES; e++) {
            float echoFrac = float(e) / float(ECHOES - 1);
            float echoRad = safeGap + 0.14 + echoFrac * (0.22 + bass * 0.08);
            float rotAng = cyc * (0.5 + uSpeed * 0.5) - echoFrac * (0.45 + mid * 0.4);
            float disp = 0.008 * (1.0 + high * 1.5);

            float dR = starCirclePolarSDF(pLayer + vec2(disp, 0.0), echoRad, nPts, morphEnv, rotAng);
            float dG = starCirclePolarSDF(pLayer, echoRad, nPts, morphEnv, rotAng);
            float dB = starCirclePolarSDF(pLayer - vec2(disp, 0.0), echoRad, nPts, morphEnv, rotAng);

            vec3 traceRGB = vec3(
                phosphorLine(dR, 0.0075),
                phosphorLine(dG, 0.0075),
                phosphorLine(dB, 0.0075)
            );
            float persistence = exp(-echoFrac * 1.75);
            vec3 tone = mix(amber, cyan, echoFrac * 0.85 + 0.15 * float(zLayer));
            col += traceRGB * tone * persistence * depthFog * (0.42 + uGlow * 0.45);
        }
    }

    col *= centerMask * smoothstep(1.20, 0.60, rad);
    vec3 reinhard = (1.0 - exp(-col * 1.3));
    col = mix(acesApprox(col), reinhard, 0.2);
    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
