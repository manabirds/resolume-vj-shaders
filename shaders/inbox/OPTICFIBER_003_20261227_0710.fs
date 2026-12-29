/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial optical fiber strands with multi-octave trigonometric domain warping, gradient-normalized iso-contours, pinpoint tip sparks, and center logo safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 32.0, "MAX": 64.0 },
    { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;

float fiberHash(float n) {
    return fract(sin(n * 127.1 + 31.7) * 43758.5453123);
}

float trigIsoField(vec2 p, float tBreath) {
    vec2 w = p;
    w += 0.16 * vec2(sin(w.y * 3.1 + tBreath), cos(w.x * 3.1 - tBreath));
    w += 0.08 * vec2(cos(w.x * 6.3 - w.y * 2.7), sin(w.y * 6.3 + w.x * 2.7));
    w += 0.04 * vec2(sin(w.y * 11.2 + tBreath * 2.0), cos(w.x * 11.2 - tBreath * 2.0));
    return sin(w.x * 4.5 + w.y * 3.2) * cos(w.y * 4.1 - w.x * 2.8);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loopAngle = (TIME / 8.0) * TAU;
    float breath = TIME * uSpeed * 0.8 + sin(loopAngle) * 0.4;

    vec2 p = uv * uScale;
    float r = length(uv);
    float rScaled = length(p);
    float safeMask = smoothstep(uCenterGap - 0.015, uCenterGap + 0.04, r);

    float count = floor(clamp(uFiberCount, 32.0, 64.0) + 0.5);
    float rawAngle = atan(p.y, p.x);
    float curl = uTipCurl * pow(max(rScaled - uCenterGap, 0.0), 1.4) * (1.0 + 0.35 * sin(loopAngle + midBand * 2.0));
    float theta = rawAngle + curl * sin(rawAngle * 3.0 + breath * 0.5);

    float sectorSize = TAU / count;
    float fiberIdx = floor((theta + PI) / sectorSize);
    float localAngle = mod(theta + PI, sectorSize) - 0.5 * sectorSize;
    float strandArcDist = abs(localAngle) * max(rScaled, uCenterGap);

    float rnd = fiberHash(fiberIdx);
    float tipRadius = uCenterGap + 0.18 + 0.36 * rnd + 0.08 * sin(loopAngle + rnd * TAU);
    float radialWindow = smoothstep(uCenterGap - 0.01, uCenterGap + 0.04, r) * (1.0 - smoothstep(tipRadius - 0.03, tipRadius + 0.015, r));

    float aaStrand = max(fwidth(strandArcDist), 0.0012);
    float strandCore = (1.0 - smoothstep(0.0022, 0.0022 + aaStrand * 1.4, strandArcDist)) * radialWindow;
    float strandHalo = exp(-strandArcDist * 140.0) * radialWindow;

    float pulseCoord = (r - uCenterGap) * 14.0 - TIME * uSpeed * uPulseRate * 3.5 + rnd * TAU;
    float dataPulse = pow(0.5 + 0.5 * sin(pulseCoord), 6.0) * (0.35 + 1.65 * lowBand);

    float tipDist = length(vec2(strandArcDist, r - tipRadius));
    float aaTip = max(fwidth(tipDist), 0.0015);
    float tipSpark = (1.0 - smoothstep(0.006, 0.006 + aaTip * 1.6, tipDist)) + exp(-tipDist * 75.0) * 0.65;
    tipSpark *= (0.65 + 1.4 * highBand + 0.35 * sin(loopAngle * 2.0 + rnd * 12.0));

    float eps = 0.004;
    float f0 = trigIsoField(p, breath);
    float fx = trigIsoField(p + vec2(eps, 0.0), breath);
    float fy = trigIsoField(p + vec2(0.0, eps), breath);
    float gradLen = max(length(vec2(fx - f0, fy - f0) / eps), 0.05);
    float isoDist = abs(f0) / gradLen;
    float isoFilament = exp(-isoDist * 28.0) * smoothstep(uCenterGap + 0.05, uCenterGap + 0.25, r) * (1.0 - smoothstep(0.55, 0.9, r));

    vec3 colCyan = vec3(0.10, 0.86, 1.0);
    vec3 colEmerald = vec3(0.14, 0.95, 0.72);
    vec3 colWhite = vec3(0.94, 0.99, 1.0);

    vec3 fiberHue = mix(colCyan, colEmerald, fract(rnd * 3.7));
    vec3 col = fiberHue * (strandCore * (0.55 + dataPulse) + strandHalo * 0.35 * uGlow);
    col += mix(fiberHue, colWhite, 0.72) * tipSpark * (0.85 + 0.65 * uGlow);
    col += mix(colEmerald, colCyan, 0.5) * isoFilament * (0.28 + 0.45 * midBand) * uGlow;
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
