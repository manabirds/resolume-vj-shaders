/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "TORUSKNOT [Layer3 / Blend: Add or Screen] - 3D parametric (p,q) torus knot neon tube fused with hyperbolic circle-inversion geodesic arcs and perimeter shimmer.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TAU = 6.28318530718;
const int SEGS = 40;

vec3 evalTorusKnot(float t, float pVal, float qVal, float scale) {
    float r = (0.34 + 0.14 * cos(qVal * t)) * scale;
    return vec3(
        r * cos(pVal * t),
        r * sin(pVal * t),
        0.16 * scale * sin(qVal * t)
    );
}

vec3 rotate3Axis(vec3 v, float ax, float ay, float az) {
    float cx = cos(ax), sx = sin(ax);
    float cy = cos(ay), sy = sin(ay);
    float cz = cos(az), sz = sin(az);
    v.yz = mat2(cx, -sx, sx, cx) * v.yz;
    v.xz = mat2(cy, -sy, sy, cy) * v.xz;
    v.xy = mat2(cz, -sz, sz, cz) * v.xy;
    return v;
}

vec3 projectKnot(vec3 p) {
    float den = max(2.1 - p.z, 0.35);
    return vec3(p.xy / den * 1.65, 1.0 / den);
}

float tubeSegDist(vec2 p, vec2 a, vec2 b, out float h) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

float hyperbolicGeodesicArcs(vec2 uv, float phase, float scale) {
    vec2 p = uv / max(scale * 0.52, 0.2);
    float r2 = max(dot(p, p), 0.06);
    vec2 z = p / r2;
    float minArc = 10.0;
    for (int f = 0; f < 4; f++) {
        float ang = phase * 0.5 + float(f) * 1.5707963;
        vec2 n = vec2(cos(ang), sin(ang));
        z -= 2.0 * min(0.0, dot(z, n)) * n;
        z = abs(z) - vec2(0.55, 0.38);
        vec2 arcCenter = vec2(1.15, 0.0);
        float dArc = abs(length(z - arcCenter) - 0.72);
        minArc = min(minArc, dArc);
    }
    float ringEnv = exp(-abs(length(uv) - 0.44 * scale) * 18.0);
    return exp(-minArc * 28.0) * ringEnv;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float mid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float pKnot = floor(uKnotP + 0.5);
    float qKnot = floor(uKnotQ + 0.5);

    float spd = max(0.25, uSpeed);
    float rx = tau8 * 0.5 * spd;
    float ry = tau8 * spd;
    float rz = 0.4 * sin(tau8);

    float aa = max(fwidth(length(uv)), 0.0012);
    vec3 col = vec3(0.0);

    vec3 cyan = vec3(0.06, 0.9, 1.0);
    vec3 violet = vec3(0.55, 0.2, 1.0);
    vec3 whiteCore = vec3(1.0, 0.98, 1.0);

    float dt = TAU / float(SEGS);
    for (int i = 0; i < SEGS; i++) {
        float t0 = float(i) * dt;
        float t1 = float(i + 1) * dt;

        vec3 w0 = rotate3Axis(evalTorusKnot(t0, pKnot, qKnot, uScale), rx, ry, rz);
        vec3 w1 = rotate3Axis(evalTorusKnot(t1, pKnot, qKnot, uScale), rx, ry, rz);
        vec3 p0 = projectKnot(w0);
        vec3 p1 = projectKnot(w1);

        float h = 0.0;
        float d = tubeSegDist(uv, p0.xy, p1.xy, h);
        float zDepth = mix(p0.z, p1.z, h);
        float depthAtt = clamp((zDepth - 0.35) * 1.4, 0.2, 1.25);

        float tubeBody = smoothstep(uTubeRadius + aa, uTubeRadius * 0.2, d);
        float tubeHalo = exp(-d / max(uTubeRadius * 1.8, 0.004)) * 0.6;
        float specHighlight = exp(-d / max(uTubeRadius * 0.45, 0.002)) * (0.45 + 1.45 * mid);

        float gradT = 0.5 + 0.5 * sin(t0 * 2.0 + tau8 * 2.0);
        vec3 tubeCol = mix(cyan, violet, gradT);

        col += tubeCol * (tubeBody + tubeHalo) * depthAtt * 0.65;
        col += whiteCore * specHighlight * depthAtt * 0.5;
    }

    float geoShimmer = hyperbolicGeodesicArcs(uv, tau8 * spd, uScale);
    col += mix(violet, cyan, 0.6) * geoShimmer * (0.35 + 0.75 * mid);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
