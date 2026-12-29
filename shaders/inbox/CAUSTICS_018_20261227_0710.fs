/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical crystal caustics with RGB chromatic dispersion, 3D perspective rotating prism wireframe rails, depth attenuation, and vertex dwell hotspots",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticChannel(vec2 p, float t, float warpAmt) {
    vec2 w = p;
    const int OCT = 4;
    for (int i = 0; i < OCT; i++) {
        float fi = float(i) + 1.0;
        w += warpAmt * 0.35 * vec2(
            sin(w.y * fi * 1.35 + t + fi),
            cos(w.x * fi * 1.35 - t * 1.1 + fi * 1.7)
        ) / fi;
    }
    return sin(w.x * 2.1 + cos(w.y * 2.3 + t)) + cos(w.y * 1.9 - sin(w.x * 2.0 - t));
}

vec3 rot3D(vec3 v, float ax, float ay) {
    float cx = cos(ax), sx = sin(ax);
    float cy = cos(ay), sy = sin(ay);
    vec3 r1 = vec3(v.x, v.y * cx - v.z * sx, v.y * sx + v.z * cx);
    return vec3(r1.x * cy + r1.z * sy, r1.y, -r1.x * sy + r1.z * cy);
}

float segDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float highSpark = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float tOsc = 0.85 * sin(cyc) * uSpeed;
    float disp = uDispersion * (1.0 + 1.2 * kick);

    vec2 pBase = uv * uScale;
    float dR = causticChannel(pBase + vec2(disp, -disp * 0.5), tOsc, uWarp + kick * 0.35);
    float dG = causticChannel(pBase, tOsc + 0.15, uWarp + kick * 0.35);
    float dB = causticChannel(pBase - vec2(disp, -disp * 0.5), tOsc + 0.30, uWarp + kick * 0.35);

    vec3 cFalloff = vec3(
        pow(1.0 / (abs(dR) + 0.01), uGlow),
        pow(1.0 / (abs(dG) + 0.01), uGlow),
        pow(1.0 / (abs(dB) + 0.01), uGlow)
    ) * 0.045;

    float camX = 0.55 * sin(cyc) * uSpeed + 0.4;
    float camY = cyc * gate + 0.45 * cos(cyc) * uSpeed;
    float railGlow = 0.0;
    float vertexHotspot = 0.0;

    const int EDGES = 6;
    for (int i = 0; i < EDGES; i++) {
        float a0 = float(i) * 1.04719755;
        float a1 = float(i + 1) * 1.04719755;
        vec3 v0 = rot3D(vec3(cos(a0) * 0.65, sin(a0) * 0.65, -0.35), camX, camY);
        vec3 v1 = rot3D(vec3(cos(a1) * 0.65, sin(a1) * 0.65,  0.35), camX, camY);
        vec3 v2 = rot3D(vec3(cos(a0) * 0.65, sin(a0) * 0.65,  0.35), camX, camY);

        float z0 = max(v0.z + 2.3, 0.3);
        float z1 = max(v1.z + 2.3, 0.3);
        float z2 = max(v2.z + 2.3, 0.3);

        vec2 p0 = v0.xy / z0 * 1.6;
        vec2 p1 = v1.xy / z1 * 1.6;
        vec2 p2 = v2.xy / z2 * 1.6;

        float dEdgeA = segDist(uv, p0, p1);
        float dEdgeB = segDist(uv, p0, p2);
        float depthAtten = 1.6 / ((z0 + z1) * 0.5);

        railGlow += (exp(-dEdgeA * 55.0) + exp(-dEdgeB * 55.0)) * depthAtten;
        vertexHotspot += exp(-length(uv - p0) * 32.0) * (1.8 / z0);
    }

    vec3 deepOcean = vec3(0.02, 0.08, 0.22);
    vec3 prismTint = cFalloff * vec3(0.65, 0.95, 1.35);
    vec3 col = deepOcean + prismTint * (1.0 + 1.8 * kick);
    col += vec3(0.35, 0.88, 1.0) * railGlow * (0.45 + 0.85 * kick);
    col += vec3(1.0, 0.85, 0.95) * vertexHotspot * (0.55 + 1.25 * highSpark);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
