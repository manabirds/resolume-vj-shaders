/*{
  "DESCRIPTION": "Minimalist brutalist architecture raymarching with hydraulic industrial grid motion for Techno visuals.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "height", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "accentGlow", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define MAX_STEPS 48
#define SURF_DIST 0.003
#define MAX_DIST 35.0

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

vec2 map(vec3 p, float t) {
    vec3 q = p;
    float scale = gridScale;
    vec2 id = floor((q.xz + scale * 0.5) / scale);
    q.xz = mod(q.xz + scale * 0.5, scale) - scale * 0.5;

    float hOffset = sin(id.x * 1.7 + id.y * 2.3 + t * 2.0) * 0.5 * pulse;
    float pillarH = height + hOffset;

    float dBox = sdBox(q - vec3(0.0, pillarH * 0.5, 0.0), vec3(scale * 0.38, pillarH * 0.5, scale * 0.38));
    float dFloor = p.y + 0.05;

    float d = min(dBox, dFloor);
    float mat = (d == dBox) ? 1.0 : 0.0;
    return vec2(d, mat);
}

void main() {
    float t = TIME * speed;
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;

    vec3 ro = vec3(0.0, 3.2, t * 2.5);
    vec3 rd = normalize(vec3(uv.x, uv.y - 0.35, 1.0));
    rd.yz *= rot(-0.3);

    float dO = 0.0;
    float mat = 0.0;
    for (int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * dO;
        vec2 res = map(p, t);
        dO += res.x * 0.65;
        mat = res.y;
        if (res.x < SURF_DIST || dO > MAX_DIST) break;
    }

    vec3 col = vec3(0.02);

    if (dO < MAX_DIST) {
        vec3 p = ro + rd * dO;
        vec3 e = vec3(0.005, 0.0, 0.0);
        vec3 n = normalize(vec3(
            map(p + e.xyy, t).x - map(p - e.xyy, t).x,
            map(p + e.yxy, t).x - map(p - e.yxy, t).x,
            map(p + e.yyx, t).x - map(p - e.yyx, t).x
        ));

        vec3 lightDir = normalize(vec3(0.5, 1.0, -0.4));
        float diff = max(dot(n, lightDir), 0.0);
        float fres = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);

        vec3 baseCol = vec3(diff * 0.75 + 0.1);
        baseCol = pow(baseCol, vec3(contrast));

        float seam = smoothstep(0.02, 0.06, abs(fract(p.y * 1.5) - 0.5));
        vec3 accent = hsv2rgb(vec3(hueShift, 0.85, 1.0)) * (1.0 - seam) * accentGlow * 2.0;

        col = baseCol + accent + fres * 0.25;

        float fog = 1.0 - exp(-dO * 0.05);
        col = mix(col, vec3(0.01, 0.02, 0.03), fog);
    }

    gl_FragColor = vec4(col, 1.0);
}