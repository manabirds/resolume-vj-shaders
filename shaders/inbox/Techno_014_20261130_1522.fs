/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist concrete block grid with dynamic hydraulic movement for industrial techno backgrounds.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "hydraulicHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, out float edgeVal, out vec2 cellId) {
    float t = TIME * speed;
    vec3 q = p;
    float size = 3.0 / gridDensity;
    cellId = floor((q.xz + size * 0.5) / size);
    q.xz = mod(q.xz + size * 0.5, size) - size * 0.5;

    float h = sin(cellId.x * 1.3 + cellId.y * 1.7 + t * 2.5) * 0.5 + 0.5;
    h = pow(h, 2.0) * hydraulicHeight * 1.5 + 0.2;

    vec3 boxSize = vec3(size * 0.42, h, size * 0.42);
    vec3 boxPos = q - vec3(0.0, h - 2.5, 0.0);
    float dBox = sdBox(boxPos, boxSize);

    vec3 dEdge = abs(boxPos) - boxSize;
    edgeVal = max(dEdge.x, max(dEdge.y, dEdge.z));

    float dFloor = p.y + 2.5;
    return min(dBox, dFloor);
}

vec3 calcNormal(vec3 p) {
    float dummy;
    vec2 id;
    vec2 e = vec2(0.003, 0.0);
    return normalize(vec3(
        map(p + e.xyy, dummy, id) - map(p - e.xyy, dummy, id),
        map(p + e.yxy, dummy, id) - map(p - e.yxy, dummy, id),
        map(p + e.yyx, dummy, id) - map(p - e.yyx, dummy, id)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;

    vec3 ro = vec3(sin(t * 0.15) * 5.0 * scale, 4.0 * scale, cos(t * 0.15) * 7.0 * scale);
    vec3 ta = vec3(0.0, -1.0, 0.0);
    vec3 ww = normalize(ta - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = cross(uu, ww);
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.2 * ww);

    float d = 0.0;
    float tMax = 45.0;
    float edgeVal = 0.0;
    vec2 cellId = vec2(0.0);
    bool hit = false;

    for(int i = 0; i < 64; i++) {
        vec3 p = ro + rd * d;
        float h = map(p, edgeVal, cellId);
        if(h < 0.001) { hit = true; break; }
        d += h * 0.75;
        if(d > tMax) break;
    }

    vec3 col = vec3(0.01, 0.015, 0.02);

    if(hit) {
        vec3 p = ro + rd * d;
        vec3 n = calcNormal(p);

        vec3 lightDir = normalize(vec3(0.6, 1.2, -0.5));
        float diff = max(dot(n, lightDir), 0.0);
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        float ao = clamp(d / 20.0, 0.2, 1.0);

        vec3 baseCol = vec3(0.12, 0.14, 0.17) * (diff * 1.3 + 0.1) * ao;
        baseCol += vec3(0.7, 0.8, 0.9) * rim * 0.25;

        float edgeGlow = smoothstep(-0.02, 0.0, edgeVal);
        vec3 accentColor = hsv2rgb(vec3(hueShift, 0.85, 1.0)) * accentIntensity;

        float pulse = sin(cellId.x * 3.0 + cellId.y * 5.0 + t * 4.0) * 0.5 + 0.5;
        baseCol += accentColor * (1.0 - edgeGlow) * pulse * 1.8;

        float fog = exp(-d * 0.04);
        col = mix(vec3(0.01, 0.015, 0.02), baseCol, fog);
    }

    if(strobe > 0.0) {
        float s = step(0.5, sin(t * 25.0)) * strobe * 0.12;
        col += vec3(s);
    }

    gl_FragColor = vec4(col, 1.0);
}