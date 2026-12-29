/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "4D tesseract hypercube undergoing smooth XW/YZ Clifford double rotation with 3D perspective projection wireframe, depth-coded rails, vertex dwell hotspots, and center logo safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uRotXW", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec4 rotate4D(vec4 v, float xwAng, float yzAng, float xzAng) {
    float cxw = cos(xwAng); float sxw = sin(xwAng);
    float cyz = cos(yzAng); float syz = sin(yzAng);
    float cxz = cos(xzAng); float sxz = sin(xzAng);

    vec4 r1 = vec4(v.x * cxw - v.w * sxw, v.y, v.z, v.x * sxw + v.w * cxw);
    vec4 r2 = vec4(r1.x, r1.y * cyz - r1.z * syz, r1.y * syz + r1.z * cyz, r1.w);
    return vec4(r2.x * cxz - r2.z * sxz, r2.y, r2.x * sxz + r2.z * cxz, r2.w);
}

vec4 project4Dto2D(vec4 p4, float camRot) {
    float wDepth = max(2.65 - p4.w, 0.55);
    vec3 p3 = p4.xyz * (1.75 / wDepth);
    float c = cos(camRot); float s = sin(camRot);
    vec3 camP = vec3(p3.x * c - p3.z * s, p3.y, p3.x * s + p3.z * c);
    float zDepth = max(3.2 - camP.z, 0.65);
    vec2 screenXY = camP.xy * (1.85 / zDepth);
    return vec4(screenXY, zDepth, wDepth);
}

float distToSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void edgeEndpoints(int edgeIdx, out vec4 v0, out vec4 v1) {
    int axis = edgeIdx / 8;
    int rem = edgeIdx - axis * 8;
    float s0 = mod(float(rem), 2.0) < 0.5 ? -1.0 : 1.0;
    float s1 = mod(floor(float(rem) * 0.5), 2.0) < 0.5 ? -1.0 : 1.0;
    float s2 = mod(floor(float(rem) * 0.25), 2.0) < 0.5 ? -1.0 : 1.0;

    if (axis == 0) {
        v0 = vec4(-1.0, s0, s1, s2);
        v1 = vec4(1.0, s0, s1, s2);
    } else if (axis == 1) {
        v0 = vec4(s0, -1.0, s1, s2);
        v1 = vec4(s0, 1.0, s1, s2);
    } else if (axis == 2) {
        v0 = vec4(s0, s1, -1.0, s2);
        v1 = vec4(s0, s1, 1.0, s2);
    } else {
        v0 = vec4(s0, s1, s2, -1.0);
        v1 = vec4(s0, s1, s2, 1.0);
    }
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float screenR = length(uv);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = clamp(audioMed, 0.0, 1.0) * uAudioGain;
    float high = clamp(audioHigh, 0.0, 1.0) * uAudioGain;

    float loopT = TIME * 0.78539816 * uSpeed;
    float xwAng = loopT * (0.85 + 0.45 * uRotXW + 0.35 * med);
    float yzAng = loopT * 0.65;
    float xzAng = 0.45 * sin(loopT);
    float camSpin = loopT * 0.35;

    float scale4D = uScale * (1.0 + 0.22 * bass);
    vec2 p = uv / max(scale4D, 0.2);
    float aa = max(length(fwidth(p)), 0.0022);

    const int EDGES = 32;
    vec3 railCol = vec3(0.0);
    vec3 vertexCol = vec3(0.0);

    vec3 nearHue = vec3(0.10, 0.92, 1.00);
    vec3 midHue = vec3(0.32, 0.44, 1.00);
    vec3 farHue = vec3(0.86, 0.22, 0.98);
    vec3 flareHue = vec3(0.95, 0.98, 1.00);

    for (int e = 0; e < EDGES; e++) {
        vec4 v0;
        vec4 v1;
        edgeEndpoints(e, v0, v1);

        vec4 r0 = rotate4D(v0, xwAng, yzAng, xzAng);
        vec4 r1 = rotate4D(v1, xwAng, yzAng, xzAng);
        vec4 p0 = project4Dto2D(r0, camSpin);
        vec4 p1 = project4Dto2D(r1, camSpin);

        float dEdge = distToSegment(p, p0.xy, p1.xy);
        float avgZ = 0.5 * (p0.z + p1.z);
        float avgW = 0.5 * (p0.w + p1.w);
        float depthAtten = exp(-max(avgZ - 1.9, 0.0) * 0.42) * exp(-max(avgW - 1.7, 0.0) * 0.32);

        float wMix = clamp((avgW - 1.65) * 0.5, 0.0, 1.0);
        vec3 edgeTint = mix(nearHue, mix(midHue, farHue, wMix), wMix);

        float core = smoothstep(0.012 + aa, 0.0, dEdge);
        float halo = exp(-dEdge * 44.0) * 0.45;
        railCol += edgeTint * (core + halo) * depthAtten;

        float dv0 = length(p - p0.xy);
        float dv1 = length(p - p1.xy);
        float dwell = exp(-dv0 * 38.0) + exp(-dv1 * 38.0);
        vertexCol += flareHue * dwell * depthAtten * (0.28 + 0.85 * high);
    }

    float safeMask = smoothstep(uCenterGap - 0.03, uCenterGap + 0.05, screenR);
    vec3 col = (railCol * 0.36 + vertexCol * 0.16) * (0.65 + uGlow * 0.95) * safeMask;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
