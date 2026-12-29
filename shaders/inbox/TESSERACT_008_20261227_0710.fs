/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 4D hypercube tesseract undergoing XW/YZ Clifford double rotation with stereographic projection and kaleidoscopic sector folding around a clean dark center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uRotXW", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float segDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

vec4 hyperVertex(float idx3, float axis, float sideVal) {
    float b0 = floor(mod(idx3, 2.0)) * 2.0 - 1.0;
    float b1 = floor(mod(idx3 * 0.5, 2.0)) * 2.0 - 1.0;
    float b2 = floor(mod(idx3 * 0.25, 2.0)) * 2.0 - 1.0;
    if (axis < 0.5) return vec4(sideVal, b0, b1, b2);
    if (axis < 1.5) return vec4(b0, sideVal, b1, b2);
    if (axis < 2.5) return vec4(b0, b1, sideVal, b2);
    return vec4(b0, b1, b2, sideVal);
}

vec2 stereoProject(vec4 v4, float axw, float ayz, float axz, float scale4, out float wDepth) {
    v4.xw = rot2(axw) * v4.xw;
    v4.yz = rot2(ayz) * v4.yz;
    v4.xz = rot2(axz) * v4.xz;
    float wPersp = 1.0 / max(2.4 - v4.w, 0.45);
    vec3 v3 = v4.xyz * wPersp;
    float zPersp = 1.0 / max(2.8 - v3.z, 0.5);
    wDepth = clamp(wPersp * zPersp * 2.1, 0.2, 1.5);
    return v3.xy * zPersp * scale4;
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float t8 = fract(TIME * 0.125) * TAU;
    float spin = t8 + TIME * uSpeed * 0.45;

    float rad = length(uv);
    float ang = atan(uv.y, uv.x);
    float sec = TAU / 4.0;
    float foldA = abs(mod(ang + 0.25 * sin(t8), sec) - 0.5 * sec);
    vec2 pFold = mix(uv, vec2(cos(foldA), sin(foldA)) * rad, 0.48);

    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.055, rad);

    float axw = spin * uRotXW + med * 1.25;
    float ayz = t8 + spin * 0.75;
    float axz = 0.45 * sin(t8);
    float scale4 = uScale * (1.22 + 0.25 * bass);
    float aa = max(fwidth(pFold.x) + fwidth(pFold.y), 0.0025);

    vec3 accum = vec3(0.0);
    const int EDGES = 32;
    for (int i = 0; i < EDGES; i++) {
        float fi = float(i);
        float axis = floor(fi / 8.0);
        float idx3 = mod(fi, 8.0);

        float d0, d1;
        vec2 p0 = stereoProject(hyperVertex(idx3, axis, -1.0), axw, ayz, axz, scale4, d0);
        vec2 p1 = stereoProject(hyperVertex(idx3, axis, 1.0), axw, ayz, axz, scale4, d1);

        float distE = segDist(pFold, p0, p1);
        float distV = min(length(pFold - p0), length(pFold - p1));
        float avgD = 0.5 * (d0 + d1);

        float edgeLine = exp(-distE / (0.011 + aa)) * (0.75 + 0.85 * uGlow);
        float edgeCore = smoothstep(0.007 + aa, 0.0, distE);
        float hotspot = exp(-distV * 24.0) * (0.45 + 1.35 * high);

        vec3 depthHue = mix(vec3(0.24, 0.16, 0.95), vec3(0.08, 0.86, 0.98), clamp(avgD - 0.3, 0.0, 1.0));
        vec3 flareHue = vec3(1.0, 0.78, 0.38);

        accum += (depthHue * edgeLine + vec3(0.92, 0.97, 1.0) * edgeCore) * avgD;
        accum += flareHue * hotspot * avgD;
    }

    vec3 col = accum * 0.13 * safeMask;
    col = (1.0 - exp(-col * 1.3));

    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
