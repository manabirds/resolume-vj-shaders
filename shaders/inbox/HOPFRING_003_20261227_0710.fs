/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stereographic 4D Hopf fibration torus fibers with 3D perspective projection, rotating camera matrix, depth-attenuated rails, vertex dwell hotspots, and center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v, float pwr) {
    return pow(clamp(v, 0.0, 1.0), pwr) * uAudioGain;
}

vec3 acesApprox(vec3 x) {
    float a = 2.51;
    float b = 0.03;
    float c = 2.43;
    float d = 0.59;
    float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

mat3 cameraRot(float ax, float ay) {
    float cx = cos(ax), sx = sin(ax);
    float cy = cos(ay), sy = sin(ay);
    mat3 rx = mat3(1.0, 0.0, 0.0, 0.0, cx, -sx, 0.0, sx, cx);
    mat3 ry = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy);
    return ry * rx;
}

vec3 projectHopf(float eta, float xi1, float xi2, mat3 camMat, float camDist) {
    float sEta = sin(eta);
    float cEta = cos(eta);
    vec4 p4 = vec4(cos(xi1) * sEta, sin(xi1) * sEta, cos(xi2) * cEta, sin(xi2) * cEta);
    float denom = max(1.35 - p4.w * 0.65, 0.35);
    vec3 p3 = camMat * (p4.xyz / denom);
    float invZ = 1.0 / max(camDist - p3.z, 0.65);
    return vec3(p3.xy * invZ * 1.45, invZ);
}

vec2 sdSegWithDwell(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    float dSeg = length(pa - ba * h);
    float dNode = min(length(p - a), length(p - b));
    return vec2(dSeg, dNode);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bass = shapedFft(audioBass, 2.5);
    float med = shapedFft(audioMed, 2.2);
    float high = shapedFft(audioHigh, 2.5);

    float safeRadius = max(uCenterGap, 0.35);
    float centerMask = smoothstep(safeRadius - 0.03, safeRadius + 0.06, length(uv));

    mat3 camMat = cameraRot(0.65 + 0.35 * sin(loopT), loopT + 0.55 * med);
    vec2 p = uv / max(uScale, 0.3);
    float eta = 0.78 + 0.14 * sin(loopT * 2.0) + 0.16 * bass;

    vec3 accum = vec3(0.0);
    const int FIBERS = 16;
    const int SEGS = 10;

    for (int f = 0; f < FIBERS; f++) {
        float phi = 6.2831853 * float(f) / float(FIBERS);
        float fiberTint = float(f) / float(FIBERS);
        vec3 colFiber = mix(
            vec3(0.08, 0.88, 1.0),
            mix(vec3(0.48, 0.25, 0.98), vec3(0.98, 0.22, 0.74), 0.5 + 0.5 * sin(phi * 2.0 + high * 2.0)),
            0.5 + 0.5 * cos(phi + loopT)
        );

        vec3 prevP = projectHopf(eta, phi, loopT, camMat, 2.6);
        for (int s = 1; s <= SEGS; s++) {
            float tSeg = 6.2831853 * float(s) / float(SEGS);
            vec3 curP = projectHopf(eta, phi + tSeg, loopT + tSeg, camMat, 2.6);
            vec2 d = sdSegWithDwell(p, prevP.xy, curP.xy);
            float depthAtten = clamp((prevP.z + curP.z) * 0.85, 0.25, 1.4);
            float aa = max(fwidth(d.x), 0.0015);
            float rail = smoothstep(0.011 + aa, 0.001, d.x) + exp(-d.x * 75.0) * 0.45;
            float dwell = exp(-d.y * 85.0) * (0.25 + 0.85 * high);
            accum += (colFiber * rail + vec3(0.92, 0.97, 1.0) * dwell) * depthAtten * 0.22;
            prevP = curP;
        }
    }

    vec3 col = accum * (0.65 + 0.85 * uGlow) * (1.0 + 0.65 * bass) * centerMask;
    col = acesApprox(col) * 1.9;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
