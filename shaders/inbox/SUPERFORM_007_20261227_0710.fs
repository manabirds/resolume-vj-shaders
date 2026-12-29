/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Gielis Superformula geometric emblem with multi-octave trigonometric domain warping, fwidth iso-contours, and harmonic breathing.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float gielisRadius(float theta, float lobes, float n1, float n2, float n3) {
    float ang = lobes * theta * 0.25;
    float t1 = pow(max(abs(cos(ang)), 1e-4), n2);
    float t2 = pow(max(abs(sin(ang)), 1e-4), n3);
    return pow(max(t1 + t2, 1e-4), -1.0 / max(n1, 0.15));
}

vec3 superPalette(float t) {
    vec3 a = vec3(0.28, 0.58, 0.85);
    vec3 b = vec3(0.32, 0.35, 0.42);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.20, 0.52);
    return a + b * cos(6.2831853 * (c * t + d));
}

float evalSuperIso(vec2 p, float lobes, float n1, float n2, float n3, float layers, float breath) {
    float r = length(p);
    float th = atan(p.y, p.x);
    float sr = gielisRadius(th, lobes, n1, n2, n3) * breath;
    float ratio = r / max(sr, 0.04);
    float ringCoord = ratio * layers;
    float contour = fract(ringCoord) - 0.5;
    float fw = max(fwidth(ringCoord), 1e-3);
    float isoLine = exp(-pow(abs(contour) / fw, 2.0) * 0.65);
    float outerFade = exp(-max(ratio - 1.15, 0.0) * 3.8);
    float innerFade = smoothstep(0.04, 0.18, ratio);
    return isoLine * outerFade * innerFade;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed * 2.0 + 0.5));
    float tAnim = loop8 * speedMul;

    vec2 p = uv / max(uScale, 0.25);
    float rot = tAnim * 0.25;
    float cr = cos(rot);
    float sr = sin(rot);
    p = vec2(cr * p.x - sr * p.y, sr * p.x + cr * p.y);

    vec2 warped = p;
    for (int oct = 0; oct < 3; oct++) {
        float fo = float(oct);
        float freq = 3.5 + fo * 2.8;
        float amp = (0.018 / (1.0 + fo * 0.9)) * (0.5 + uMorph + midBand * 0.9);
        warped += amp * vec2(
            sin(warped.y * freq + tAnim * (1.0 + fo)),
            cos(warped.x * freq - tAnim * (1.0 + fo))
        );
    }

    float morphOsc = clamp(uMorph + 0.22 * sin(tAnim) + midBand * 0.35, 0.0, 1.0);
    float n1 = mix(0.42, 1.45, morphOsc);
    float n2 = mix(1.85, 0.65, morphOsc);
    float n3 = mix(0.85, 1.75, morphOsc);
    float breath = 0.36 * (1.0 + 0.08 * sin(tAnim * 2.0) + 0.16 * lowBand);

    vec2 disp = normalize(warped + vec2(1e-4, 1e-4)) * (0.005 + 0.008 * highBand);
    float isoR = evalSuperIso(warped - disp, floor(uLobes + 0.5), n1, n2, n3, uLayers, breath);
    float isoG = evalSuperIso(warped, floor(uLobes + 0.5), n1, n2, n3, uLayers, breath);
    float isoB = evalSuperIso(warped + disp, floor(uLobes + 0.5), n1, n2, n3, uLayers, breath);

    vec3 pal = superPalette(length(warped) * 1.4 + tAnim * 0.15 + highBand * 0.25);
    vec3 col = vec3(isoR, isoG, isoB) * mix(pal, vec3(0.88, 0.98, 1.0), 0.45) * uGlow * (1.0 + lowBand * 0.75);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }

    gl_FragColor = vec4(col, alpha);
}
