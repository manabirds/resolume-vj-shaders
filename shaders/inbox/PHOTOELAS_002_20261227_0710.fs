/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Circular Polariscope Photoelastic Isochromatic Stress Fringe Frame with Hexagonal Lattice Folding and Logo Safe Zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0, "LABEL": "Stress Speed" },
    { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0, "LABEL": "Fringe Frequency" },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72, "LABEL": "Center Safe Gap" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5, "LABEL": "Glow Intensity" },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0, "LABEL": "Audio Gain" }
  ]
}*/
float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

mat2 rot2d(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
    vec2 q = fract(p * vec2(123.34, 456.21));
    q += dot(q, q + 45.32);
    return fract(q.x * q.y);
}

vec4 hexLattice(vec2 p) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(p, r) - h;
    vec2 b = mod(p - h, r) - h;
    vec2 gv = dot(a, a) < dot(b, b) ? a : b;
    vec2 id = p - gv;
    float hexEdge = 0.5 - max(abs(gv.x), dot(abs(gv), normalize(r)));
    return vec4(gv.x, gv.y, hexEdge, hash21(id));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float r = length(uv);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.07, r);
    if (safeMask <= 0.001) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }

    float rotAngle = loopT * floor(uSpeed * 2.0 + 0.5) * 0.5 + 0.45 * med;
    vec2 pRot = uv * rot2d(rotAngle);

    float stressMag = 0.0;
    const int POLES = 4;
    for (int i = 0; i < POLES; i++) {
        float ang = float(i) * 1.5707963 + 0.78539816;
        vec2 loadPt = vec2(cos(ang), sin(ang)) * 0.72;
        vec2 d = pRot - loadPt;
        float dist2 = max(dot(d, d), 0.025);
        stressMag += 0.25 / dist2;
    }

    vec4 hx = hexLattice(pRot * 5.5);
    float sparsityMask = smoothstep(0.18, 0.68, hx.w);
    float hexBorder = 1.0 - smoothstep(0.01, 0.045 + max(fwidth(hx.z), 1e-4), hx.z);
    float diagWave = 0.5 + 0.5 * sin(dot(uv, vec2(0.7071068, 0.7071068)) * 8.0 - loopT * 2.0);

    float fringeOrder = stressMag * (uFringeFreq * (1.0 + 0.32 * bass)) * 0.28 + diagWave * 2.4 + hx.z * 3.0;
    vec3 birefringence = 0.5 + 0.5 * cos(fringeOrder * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.8, 1.7));

    float contourLine = abs(sin(fringeOrder * 3.14159265));
    float contourAA = max(fwidth(fringeOrder), 1e-4);
    float crispContour = 1.0 - smoothstep(0.04, 0.16 + contourAA * 0.5, contourLine);

    vec3 col = birefringence * (0.45 + 0.65 * crispContour) * uGlow;
    col += vec3(0.96, 0.88, 0.66) * (hexBorder * sparsityMask * (0.35 + 0.85 * high) + diagWave * crispContour * 0.35);
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
