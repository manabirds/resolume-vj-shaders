/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kleinian Schottky Circle-Inversion Limit Set Frame with Polar Spiral Symmetry and Center Safe Zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0, "LABEL": "Orbit Speed" },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2, "LABEL": "Hyperbolic Scale" },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72, "LABEL": "Center Safe Gap" },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06, "LABEL": "Arc Line Width" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5, "LABEL": "Glow Intensity" },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0, "LABEL": "Audio Gain" }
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

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float r = length(uv);
    float safeGap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(safeGap, safeGap + 0.08, r);
    if (safeMask <= 0.001) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }

    float theta = atan(uv.y, uv.x + 1e-6);
    float beatRipple = 0.035 * bass * sin(14.0 * r - loopT * 2.0);
    float logR = log(max(r + beatRipple, 1e-4));

    float spiralSym = theta + 0.38 * logR + loopT * floor(uSpeed * 2.0 + 0.5) * 0.5 + 0.3 * med;
    float counterWave = 0.5 + 0.5 * cos(6.0 * (theta - 0.42 * logR - loopT * 0.5));

    vec2 q = vec2(cos(spiralSym), sin(spiralSym)) * (r + beatRipple) * uScale;
    float scaleFactor = 1.0;

    float cRad = 0.72 + 0.07 * sin(loopT) + 0.08 * bass;
    float cRad2 = cRad * cRad;
    vec2 cCenter = vec2(1.02, 0.0);

    const int MAX_INV = 18;
    float minArcDist = 1e5;
    float pearlTrap = 1e5;

    for (int i = 0; i < MAX_INV; i++) {
        q = abs(q);
        if (q.x < q.y) {
            q = q.yx;
        }
        q *= rot2d(0.04 * sin(loopT) + 0.06 * med);

        vec2 dVec = q - cCenter;
        float d2 = max(dot(dVec, dVec), 1e-5);
        if (d2 < cRad2) {
            float inv = cRad2 / d2;
            q = cCenter + dVec * inv;
            scaleFactor *= inv;
        }

        float circleBoundary = abs(sqrt(d2) - cRad) / max(scaleFactor, 1e-4);
        minArcDist = min(minArcDist, circleBoundary);

        float diagDist = abs(q.x - q.y) / max(scaleFactor, 1e-4);
        pearlTrap = min(pearlTrap, max(circleBoundary, diagDist));
    }

    float aa = max(fwidth(minArcDist), 1e-4);
    float arcLine = 1.0 - smoothstep(uLineWidth * 0.35, uLineWidth + aa * 1.4, minArcDist);
    float arcHalo = exp(-minArcDist / max(uLineWidth * 2.8, 0.01));
    float pearls = exp(-pearlTrap * 90.0) * (0.45 + 0.95 * high);

    vec3 colSapphire = vec3(0.08, 0.38, 0.95);
    vec3 colAqua = vec3(0.16, 0.90, 0.98);
    vec3 colViolet = vec3(0.74, 0.32, 0.98);
    vec3 colPearl = vec3(0.98, 0.95, 1.00);

    vec3 col = mix(colSapphire, colAqua, clamp(arcHalo, 0.0, 1.0));
    col = mix(col, colViolet, counterWave * 0.55);
    col = col * (arcHalo * uGlow * (0.85 + 0.55 * bass)) + colPearl * (arcLine * 1.15 + pearls);
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
