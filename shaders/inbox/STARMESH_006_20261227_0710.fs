/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred geometry star polygon chord lattice with hexagonal/triangular lattice folding, diagonal phase wave, and center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 12.0, "MIN": 8.0, "MAX": 16.0 },
    { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TAU 6.28318530718

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

// Hexagonal / triangular lattice folding returning edge distance and cell hash
vec2 hexTriLattice(vec2 p) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(p, r) - h;
    vec2 b = mod(p - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = floor((p - gv) / h + 0.5);
    float dHex = max(abs(gv.x), dot(abs(gv), normalize(r)));
    float edgeDist = abs(0.5 - dHex);
    float triDist = min(abs(gv.x), min(abs(dot(gv, vec2(0.8660254, 0.5))), abs(dot(gv, vec2(0.8660254, -0.5)))));
    return vec2(min(edgeDist, triDist), hash21(id));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float low  = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(uAudioMid, audioMed),  0.0, 1.0), 2.5);
    float high = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    float r = length(uv);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.065, r);

    vec2 p = uv / max(uScale, 0.1);
    float nVerts = clamp(floor(uVertices + 0.5), 8.0, 16.0);
    float cStep = clamp(floor(uChordStep + 0.5), 2.0, 7.0);

    // Angular folding into star polygon symmetry + subtle rotation
    float rot = tLoop * 0.25 + mid * 0.4;
    vec2 rp = mat2(cos(rot), -sin(rot), sin(rot), cos(rot)) * p;
    float polyR = gap + 0.38 + 0.05 * sin(tLoop * 2.0) + 0.06 * low;

    float chordLight = 0.0;
    float intersectBoost = 0.0;

    const int MAX_VERTS = 16;
    for (int i = 0; i < MAX_VERTS; i++) {
        if (i < int(nVerts)) {
            float a0 = float(i) * TAU / nVerts;
            float a1 = mod(float(i) + cStep, nVerts) * TAU / nVerts;
            vec2 v0 = polyR * vec2(cos(a0), sin(a0));
            vec2 v1 = polyR * vec2(cos(a1), sin(a1));

            float d = sdSegment(rp, v0, v1);
            float fw = max(fwidth(d), 0.0016);
            float line = 1.0 - smoothstep(0.0, fw * 1.9, d);
            float glow = exp(-d * 42.0) * 0.35 * uGlow;
            chordLight += line + glow;
            intersectBoost += line;
        }
    }

    // Hexagonal/triangular lattice folding with cell-hash sparsity & diagonal phase wave
    vec2 hex = hexTriLattice(rp * 5.5);
    float fwHex = max(fwidth(hex.x), 0.002);
    float hexLine = (1.0 - smoothstep(0.0, fwHex * 1.8, hex.x)) * step(0.42, hex.y);
    float diagWave = 0.5 + 0.5 * sin(dot(uv, vec2(0.7071, 0.7071)) * 9.0 - tLoop * 3.0);
    float phasePulse = pow(diagWave, 3.0);

    // Outer resonant rings
    float ringA = abs(r - polyR);
    float ringB = abs(r - (gap + 0.03));
    float ringLine = (1.0 - smoothstep(0.0, max(fwidth(ringA), 0.002) * 2.0, ringA))
                   + (1.0 - smoothstep(0.0, max(fwidth(ringB), 0.002) * 2.0, ringB));

    vec3 iceWhite = vec3(0.95, 0.99, 1.0);
    vec3 elecCyan = vec3(0.08, 0.90, 1.0);
    vec3 aqua     = vec3(0.16, 0.96, 0.74);
    vec3 violetGold = mix(vec3(0.55, 0.25, 1.0), vec3(1.0, 0.78, 0.28), phasePulse);

    float radialT = clamp((r - gap) / 0.55, 0.0, 1.0);
    vec3 chordCol = mix(elecCyan, aqua, smoothstep(0.15, 0.7, radialT));
    chordCol = mix(chordCol, iceWhite, clamp((intersectBoost - 1.0) * 0.55, 0.0, 1.0));

    vec3 col = chordCol * chordLight * (0.55 + 0.95 * low + 0.55 * high)
             + violetGold * (ringLine * 0.85 + hexLine * (0.28 + 0.85 * phasePulse) * (0.6 + high));
    col *= safeMask * (0.7 + uGlow * 0.55);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
