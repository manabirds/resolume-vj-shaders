/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite specular wet-floor neon arch corridor with analytic perspective, hexagonal lattice folding, cell-hash sparsity, and diagonal phase wave [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float cellHash(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

float sdRoundArch(vec2 p, vec2 sz) {
    vec2 q = vec2(abs(p.x), p.y);
    float dTop = length(vec2(q.x, max(q.y - sz.y * 0.25, 0.0))) - sz.x;
    float dPillar = q.x - sz.x;
    return (q.y > sz.y * 0.25) ? dTop : max(dPillar, -q.y);
}

vec3 hexLatticeFold(vec2 p) {
    const vec2 s = vec2(1.0, 1.7320508);
    vec2 a = mod(p, s) - 0.5 * s;
    vec2 b = mod(p - 0.5 * s, s) - 0.5 * s;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = p - gv;
    float edge = 0.5 - max(abs(gv.x), dot(abs(gv), normalize(s)));
    return vec3(edge, id.x, id.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopT = fract(TIME / 8.0);
    float loopPhase = loopT * 6.28318530718 * cyc;

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float med  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    bool isFloor = (uv.y < 0.0);
    float ripple = sin(uv.x * 24.0 + 1.8 / max(abs(uv.y), 0.04) - loopPhase * 2.0) * 0.018 * uReflectBlur;
    vec2 p = vec2(uv.x + (isFloor ? ripple : 0.0), abs(uv.y));
    float reflAtt = isFloor ? mix(0.32, 0.72, pow(1.0 - clamp(p.y * 2.0, 0.0, 1.0), 2.0)) : 1.0;

    float diagWave = 0.5 + 0.5 * sin((uv.x + uv.y) * 5.5 - loopPhase * 2.0);
    vec2 floorProj = vec2(uv.x / max(abs(uv.y), 0.04), 1.0 / max(abs(uv.y), 0.04) + loopT * cyc * 6.0);
    vec3 hexData = hexLatticeFold(floorProj * 1.4 * uScale);
    float hexSpark = step(0.42, cellHash(floor(hexData.yz * 2.0 + 0.5)));
    float hexLine = 1.0 - smoothstep(0.02, 0.055, hexData.x);

    vec3 col = mix(vec3(0.01, 0.02, 0.06), vec3(0.03, 0.06, 0.14), exp(-p.y * 5.0));
    if (isFloor) {
        col += vec3(0.05, 0.55, 0.85) * hexLine * hexSpark * (0.25 + 0.65 * diagWave) * exp(-abs(uv.y) * 2.2);
    }

    float zTravel = fract(loopT * cyc * 4.0) * uArchSpacing;
    const int N_ARCH = 22;
    float fwBase = max(fwidth(uv.y), 0.0015);

    for (int i = 0; i < N_ARCH; i++) {
        float fi = float(i);
        float z = 0.35 + (fi + (1.0 - zTravel / max(uArchSpacing, 0.05))) * uArchSpacing;
        vec2 archCoord = p * z * uScale;
        float dArch = abs(sdRoundArch(archCoord, vec2(0.48, 0.62)));

        float lineWidth = 0.014 * z;
        float core = 1.0 - smoothstep(lineWidth, lineWidth + fwBase * z * 1.8, dArch);
        float halo = exp(-dArch / max(0.05 * z, 0.005)) * 0.42 * uGlow;

        float wave = 0.5 + 0.5 * sin(z * 3.5 - loopPhase * 2.0 + diagWave * 1.8);
        float fog = exp(-z * uFogDensity * 0.42);
        float energy = (0.45 + 1.15 * bass * wave + 0.65 * med * diagWave) * fog * reflAtt;

        vec3 archCol = mix(vec3(0.05, 0.85, 1.0), vec3(0.88, 0.22, 0.92), 0.5 + 0.5 * sin(fi * 0.45 - loopPhase));
        col += archCol * (core * 1.35 + halo) * energy;
        col += vec3(0.85, 0.96, 1.0) * core * high * 0.6 * fog * reflAtt;
    }

    col += vec3(0.12, 0.42, 0.95) * exp(-abs(uv.y) * 18.0) * (0.4 + 0.8 * bass);
    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
