/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Gielis Superformula geometric emblem with polar logarithmic spiral symmetry, counter-rotating radial interference, and concentric fwidth contours",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float gielisRadius(float theta, float m, float n1, float n2, float n3) {
    float a = 1.0;
    float b = 1.0;
    float t1 = abs(cos(m * theta * 0.25) / a);
    float t2 = abs(sin(m * theta * 0.25) / b);
    float p1 = (t1 > 0.0001) ? pow(t1, n2) : 0.0;
    float p2 = (t2 > 0.0001) ? pow(t2, n3) : 0.0;
    float sum = max(p1 + p2, 0.0001);
    return pow(sum, -1.0 / max(n1, 0.15));
}

vec3 iceCosPalette(float t) {
    return 0.5 + 0.5 * cos(6.28318530 * (t + vec3(0.0, 0.16, 0.36)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float lowIn = max(audioBass, uAudioLow);
    float midIn = max(audioMed, uAudioMid);
    float highIn = max(audioHigh, uAudioHigh);
    float low = (lowIn > 0.0001) ? pow(clamp(lowIn, 0.0, 1.0), 2.5) : 0.0;
    float mid = (midIn > 0.0001) ? pow(clamp(midIn, 0.0, 1.0), 2.5) : 0.0;
    float high = (highIn > 0.0001) ? pow(clamp(highIn, 0.0, 1.0), 2.5) : 0.0;

    float r = length(uv) / max(uScale, 0.1);
    float theta = atan(uv.y, uv.x);
    float spiralTheta = theta + log(max(r, 0.001)) * (0.28 + 0.22 * sin(t)) + t * 0.5;
    float counterWave = 0.025 * sin(theta * uLobes - t * 2.0) * (0.4 + mid) + 0.03 * sin(r * 16.0 - t * 4.0) * low;

    float morphOsc = clamp(uMorph + 0.15 * sin(t) + mid * 0.25, 0.0, 1.0);
    float n1 = mix(0.45, 2.2, morphOsc);
    float n2 = mix(1.8, 0.75, morphOsc);
    float n3 = mix(1.8, 1.35, morphOsc);

    float rTarget = gielisRadius(spiralTheta, uLobes, n1, n2, n3) * 0.42;
    float rTargetChroma = gielisRadius(spiralTheta + 0.035, uLobes, n1, n2, n3) * 0.42;

    float dMain = (r + counterWave) - rTarget;
    float dChroma = (r + counterWave) - rTargetChroma;

    float phaseMain = fract(dMain * uLayers - t * 0.8) - 0.5;
    float phaseChroma = fract(dChroma * uLayers - t * 0.8) - 0.5;

    float fwMain = max(fwidth(dMain * uLayers), 0.0001);
    float fwChroma = max(fwidth(dChroma * uLayers), 0.0001);

    float ringMain = 1.0 - smoothstep(0.0, 1.8, abs(phaseMain) / fwMain);
    float ringChroma = 1.0 - smoothstep(0.0, 2.0, abs(phaseChroma) / fwChroma);
    float halo = exp(-abs(phaseMain) * 7.5) * 0.45;

    float env = smoothstep(1.2, 0.05, r) * smoothstep(0.02, 0.12, r);
    vec3 grad = mix(vec3(0.25, 0.85, 1.15), iceCosPalette(r * 0.7 + morphOsc * 0.4 + t * 0.12), 0.65);

    vec3 col = grad * (ringMain * 1.15 + halo) * (0.6 + uGlow * 0.7 + high * 1.1);
    col += vec3(0.55, 0.35, 1.15) * ringChroma * (0.35 + high * 0.8);
    col *= env;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
