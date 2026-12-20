/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D Parametric Torus Knot Neon Tube",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 getKnotPoint(float theta, float p, float q, float r1, float r2) {
    float r = r1 + r2 * cos(q * theta);
    return vec3(r * cos(p * theta), r * sin(p * theta), -r2 * sin(q * theta));
}

vec3 rotate3D(vec3 pt, vec3 ang) {
    vec2 c = cos(ang.xy), s = sin(ang.xy);
    mat2 rx = mat2(c.x, -s.x, s.x, c.x);
    mat2 ry = mat2(c.y, -s.y, s.y, c.y);
    pt.yz = rx * pt.yz;
    pt.xz = ry * pt.xz;
    return pt;
}

float segDist2D(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec3 rot = vec3(t * 0.8, t * 1.1, t * 0.5);

    float minDist = 999.0;
    float depthAtMin = 0.0;
    float segPhaseAtMin = 0.0;

    const int STEPS = 40;
    float stepSize = 6.2831853 / float(STEPS);

    vec3 prevP3 = getKnotPoint(0.0, uKnotP, uKnotQ, 0.45 * uScale, 0.18 * uScale);
    prevP3 = rotate3D(prevP3, rot);
    vec2 prevP2 = prevP3.xy * (1.6 / (2.2 + prevP3.z));

    for (int i = 1; i <= STEPS; i++) {
        float theta = float(i) * stepSize;
        vec3 curP3 = getKnotPoint(theta, uKnotP, uKnotQ, 0.45 * uScale, 0.18 * uScale);
        curP3 = rotate3D(curP3, rot);
        vec2 curP2 = curP3.xy * (1.6 / (2.2 + curP3.z));
        float d = segDist2D(uv, prevP2, curP2);
        if (d < minDist) {
            minDist = d;
            depthAtMin = 0.5 * (prevP3.z + curP3.z);
            segPhaseAtMin = theta / 6.2831853;
        }
        prevP2 = curP2;
    }

    float zAtten = smoothstep(-0.6, 0.6, depthAtMin);
    float tube = smoothstep(uTubeRadius, 0.0, minDist);
    float glow = uTubeRadius / max(minDist, 0.001) * 0.18;

    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 3.0;
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 violet = vec3(0.7, 0.2, 1.0);
    vec3 white = vec3(1.0, 1.0, 1.0);

    vec3 tubeCol = mix(cyan, violet, sin(segPhaseAtMin * 6.2831853 + hueShift * 6.2831853) * 0.5 + 0.5);
    vec3 col = (tube * white * 1.8 + (tube + glow) * tubeCol * 1.4) * (0.4 + 0.8 * zAtten);
    col *= (1.0 + audioBoost);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
