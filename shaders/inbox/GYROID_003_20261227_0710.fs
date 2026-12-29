/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Triply Periodic Gyroid Minimal-Surface Shell with 3D Perspective Wireframe Lattice Rails and Fresnel Rim Emission [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0, "LABEL": "Glide Speed" },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5, "LABEL": "Gyroid Scale" },
    { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32, "LABEL": "Shell Thickness" },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65, "LABEL": "Center Safe Gap" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5, "LABEL": "Rim Glow" },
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

float gyroidField(vec3 p, float scale, float thick) {
    vec3 q = p * scale;
    float g = dot(sin(q), cos(q.yzx));
    return (abs(g) - thick) / max(scale, 0.5);
}

vec3 calcNormal(vec3 p, float scale, float thick) {
    vec2 e = vec2(0.0025, 0.0);
    return normalize(vec3(
        gyroidField(p + e.xyy, scale, thick) - gyroidField(p - e.xyy, scale, thick),
        gyroidField(p + e.yxy, scale, thick) - gyroidField(p - e.yxy, scale, thick),
        gyroidField(p + e.yyx, scale, thick) - gyroidField(p - e.yyx, scale, thick)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float r = length(uv);
    float centerMask = (uCenterGap > 0.005) ? smoothstep(uCenterGap, uCenterGap + 0.08, r) : 1.0;
    if (centerMask <= 0.001) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }

    float camAnim = loopT * floor(uSpeed * 2.0 + 0.5) * 0.5;
    vec3 ro = vec3(0.45 * sin(camAnim), 0.35 * cos(camAnim), -2.4 + 0.35 * sin(camAnim) + 0.25 * bass);
    vec3 rd = normalize(vec3(uv, 1.15));

    rd.xz *= rot2d(0.28 * sin(camAnim) + 0.25 * med);
    rd.xy *= rot2d(0.18 * cos(camAnim));

    float effScale = uScale * (1.0 + 0.08 * sin(loopT));
    float effThick = uThickness * (1.0 + 0.35 * bass);

    const int MAX_STEPS = 56;
    const float HIT_EPSILON = 0.0025;
    float t = 0.15;
    float glowAccum = 0.0;
    bool hit = false;

    for (int i = 0; i < MAX_STEPS; i++) {
        vec3 pos = ro + rd * t;
        pos.xy *= rot2d(0.12 * pos.z * (0.4 + med));
        float d = gyroidField(pos, effScale, effThick);
        glowAccum += exp(-abs(d) * 24.0) * 0.032;
        if (abs(d) < HIT_EPSILON || t > 5.5) {
            hit = abs(d) < HIT_EPSILON;
            break;
        }
        t += max(abs(d) * 0.72, 0.012);
    }

    vec3 col = vec3(0.0);
    float depthAtten = exp(-t * 0.34);

    if (hit) {
        vec3 pHit = ro + rd * t;
        pHit.xy *= rot2d(0.12 * pHit.z * (0.4 + med));
        vec3 n = calcNormal(pHit, effScale, effThick);
        float fresnel = pow(1.0 - abs(dot(n, rd)), 2.6);

        vec3 gp = pHit * effScale;
        float railMetric = min(abs(sin(gp.x)), min(abs(sin(gp.y)), abs(sin(gp.z))));
        float aa = max(fwidth(railMetric), 1e-4);
        float railMask = 1.0 - smoothstep(0.03, 0.09 + aa * 2.0, railMetric);
        float vertexHotspot = exp(-length(sin(gp)) * 3.5) * (0.5 + 0.8 * high);

        float hueAngle = loopT + gp.z * 0.35 + med * 1.2;
        vec3 rimPalette = 0.55 + 0.45 * cos(hueAngle + vec3(0.0, 2.09439, 4.18879));
        vec3 dispShift = vec3(0.95, 1.00, 1.08) + vec3(0.08, 0.0, -0.08) * high;

        col += rimPalette * dispShift * (fresnel * 1.25 + railMask * 0.85) * depthAtten;
        col += vec3(0.95, 0.98, 1.00) * vertexHotspot * depthAtten;
    }

    vec3 ambientHue = 0.5 + 0.5 * cos(loopT + r * 2.0 + vec3(0.2, 2.2, 4.2));
    col += ambientHue * glowAccum * uGlow * (0.75 + 0.75 * bass) * depthAtten;
    col *= centerMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
