/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Double-helix glowing strands and pseudo-3D rung bridges with multi-octave trigonometric domain warping and gradient-normalized iso-contour filaments.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
        { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
        { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
        { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 },
        { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
    ]
}*/
const int WARP_OCTAVES = 4;

float sdSegmentHelix(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

float domainWarpIso(vec2 p, float loopPhase) {
    vec2 w = p;
    float accum = 0.0;
    float amp = 0.5;
    for (int i = 0; i < WARP_OCTAVES; i++) {
        w += amp * vec2(sin(w.y * 3.1 + loopPhase), cos(w.x * 2.9 - loopPhase));
        accum += sin(w.x * 4.5 + w.y * 3.5) * amp;
        amp *= 0.55;
    }
    return accum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopPhase = TIME * 0.78539816;
    float midAudio = max(pow(clamp(audioMed, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5));

    float diag = 0.58;
    float c = cos(diag);
    float s = sin(diag);
    vec2 p = vec2(c * uv.x - s * uv.y, s * uv.x + c * uv.y);

    float breathe = 1.0 + 0.08 * sin(loopPhase * 2.0);
    float phaseArg = p.x * uTwist + TIME * uSpeed;
    float amp = 0.24 * breathe;

    float y1 = sin(phaseArg) * amp;
    float y2 = -y1;
    float z1 = cos(phaseArg);
    float z2 = -z1;

    float d1 = abs(p.y - y1);
    float d2 = abs(p.y - y2);

    float w1 = uGlow * (0.75 + 0.55 * (0.5 + 0.5 * z1));
    float w2 = uGlow * (0.75 + 0.55 * (0.5 + 0.5 * z2));

    float strand1 = exp(-d1 / max(w1, 0.002)) * (0.55 + 0.65 * smoothstep(-0.6, 0.8, z1));
    float strand2 = exp(-d2 / max(w2, 0.002)) * (0.55 + 0.65 * smoothstep(-0.6, 0.8, z2));

    float rungCell = (floor(p.x * uRungFreq) + 0.5) / uRungFreq;
    float rungPhase = rungCell * uTwist + TIME * uSpeed;
    float ry1 = sin(rungPhase) * amp;
    float ry2 = -ry1;
    float dRung = sdSegmentHelix(p, vec2(rungCell, ry1), vec2(rungCell, ry2));
    float rungGlow = exp(-dRung / max(uGlow * 0.85, 0.002)) * (0.55 + midAudio * 1.9);

    float isoVal = domainWarpIso(p * 1.8, loopPhase);
    float isoGrad = max(fwidth(isoVal), 1e-4);
    float isoLine = exp(-abs(isoVal) / (isoGrad * 3.0 + 0.02)) * exp(-abs(p.y) * 5.2);

    vec3 cyan = vec3(0.10, 0.88, 1.0);
    vec3 emerald = vec3(0.15, 0.96, 0.62);
    vec3 iceWhite = vec3(0.92, 0.98, 1.0);

    vec3 col = mix(cyan, iceWhite, smoothstep(0.0, 0.8, z1)) * strand1;
    col += mix(emerald, iceWhite, smoothstep(0.0, 0.8, z2)) * strand2;
    col += mix(emerald, cyan, 0.5) * rungGlow * 0.9;
    col += vec3(0.30, 0.82, 1.0) * isoLine * (0.35 + midAudio * 0.75);

    col *= smoothstep(1.15, 0.75, abs(uv.x));
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
