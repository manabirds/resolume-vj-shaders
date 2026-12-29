/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric (p,q) torus knot neon tube with kaleidoscopic N-fold angular sector folding and clean center logo safe zone",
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
vec3 torusKnotPos(float t, float p, float q, float sc) {
    float r = 0.52 + 0.24 * cos(q * t);
    return vec3(r * cos(p * t), r * sin(p * t), 0.28 * sin(q * t)) * sc;
}

vec3 rotate3Axis(vec3 v, float ax, float ay, float az) {
    float cx = cos(ax), sx = sin(ax);
    float cy = cos(ay), sy = sin(ay);
    float cz = cos(az), sz = sin(az);
    vec3 a = vec3(v.x, v.y * cx - v.z * sx, v.y * sx + v.z * cx);
    vec3 b = vec3(a.x * cy + a.z * sy, a.y, -a.x * sy + a.z * cy);
    return vec3(b.x * cz - b.y * sz, b.x * sz + b.y * cz, b.z);
}

float lineSegDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float mid  = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float rotPhase = cyc * gate + 0.65 * sin(cyc) * uSpeed;

    float rLen = length(uv);
    float centerMask = smoothstep(0.35, 0.44, rLen);

    float ang = atan(uv.y, uv.x);
    float sectorWidth = 6.28318530718 / 6.0;
    float foldAng = abs(mod(ang + 0.5 * sectorWidth, sectorWidth) - 0.5 * sectorWidth);
    vec2 kaleidoUV = rLen * vec2(cos(foldAng), sin(foldAng));
    vec2 evalUV = mix(uv, kaleidoUV, 0.38 * smoothstep(0.38, 0.65, rLen));

    float pVal = floor(uKnotP + 0.5);
    float qVal = floor(uKnotQ + 0.5);
    float ax = rotPhase * 0.5 + 0.4;
    float ay = rotPhase;
    float az = 0.5 * sin(cyc) * uSpeed;

    const int SEGMENTS = 40;
    float minD = 100.0;
    float bestDepth = 1.0;
    float bestParam = 0.0;

    vec3 prev3 = rotate3Axis(torusKnotPos(0.0, pVal, qVal, uScale), ax, ay, az);
    vec2 prev2 = prev3.xy / max(2.2 - prev3.z, 0.35) * 1.45;

    for (int i = 1; i <= SEGMENTS; i++) {
        float fi = float(i) / float(SEGMENTS);
        float t = fi * 6.28318530718;
        vec3 cur3 = rotate3Axis(torusKnotPos(t, pVal, qVal, uScale), ax, ay, az);
        float zPersp = max(2.2 - cur3.z, 0.35);
        vec2 cur2 = cur3.xy / zPersp * 1.45;

        float d = lineSegDist(evalUV, prev2, cur2);
        if (d < minD) {
            minD = d;
            bestDepth = clamp(1.35 / zPersp, 0.25, 1.35);
            bestParam = fi;
        }
        prev2 = cur2;
    }

    float fw = max(fwidth(minD), 0.0012);
    float tubeCore = 1.0 - smoothstep(0.0, uTubeRadius + fw * 1.5, minD);
    float tubeGlow = exp(-minD / max(uTubeRadius * 2.2, 0.006));

    vec3 elecCyan = vec3(0.08, 0.92, 1.0);
    vec3 royalViolet = vec3(0.55, 0.18, 1.0);
    vec3 tubeCol = mix(elecCyan, royalViolet, 0.5 + 0.5 * sin(bestParam * 6.2831853 + rotPhase));

    float specPulse = 0.45 + 1.65 * mid + 0.85 * high;
    vec3 col = tubeCol * (tubeGlow * 0.85 + tubeCore * 1.15) * bestDepth;
    col += vec3(0.95, 0.98, 1.0) * pow(clamp(tubeCore, 0.0, 1.0), 2.5) * specPulse * bestDepth;
    col *= centerMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
