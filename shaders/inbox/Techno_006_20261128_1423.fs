/*{
  "DESCRIPTION": "Stark brutalist hydraulic structure grid designed for Techno Layer 3 overlays.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "morph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "accentColor", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p, out float glow) {
    float t = TIME * speed;
    p.z += t * 3.0;
    vec3 c = vec3(4.0 / density, 4.0 / density, 2.0);
    p.xy *= rot(p.z * 0.05);
    vec3 q = mod(p + 0.5 * c, c) - 0.5 * c;
    q.xy *= rot(sin(p.z * 0.2 + t) * morph * 0.8);
    float b1 = sdBox(q, vec3(0.55, 0.55, 0.75));
    float b2 = sdBox(q, vec3(0.65, 0.1, 0.8));
    float d = min(b1, b2);
    glow += 0.01 / (0.01 + abs(d));
    return d * 0.75;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.2));
    float t = 0.0;
    float glow = 0.0;
    float d;
    vec3 p;
    for (int i = 0; i < 46; i++) {
        p = ro + rd * t;
        d = map(p, glow);
        t += d;
        if (d < 0.002 || t > 18.0) break;
    }
    vec3 col = vec3(0.0);
    if (t < 18.0) {
        vec2 e = vec2(0.005, 0.0);
        float dummy;
        vec3 n = normalize(vec3(
            map(p + e.xyy, dummy) - map(p - e.xyy, dummy),
            map(p + e.yxy, dummy) - map(p - e.yxy, dummy),
            map(p + e.yyx, dummy) - map(p - e.yyx, dummy)
        ));
        vec3 lightDir = normalize(vec3(0.5, 1.0, -1.0));
        float diff = max(dot(n, lightDir), 0.0);
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        vec3 baseColor = vec3(0.12, 0.14, 0.18);
        vec3 accent = hsv2rgb(vec3(fract(hueShift + accentColor), 0.85, 1.0));
        col = baseColor * diff + accent * rim * pulseIntensity;
        col *= exp(-0.15 * t);
    }
    vec3 glowCol = hsv2rgb(vec3(fract(hueShift), 0.7, 1.0)) * (glow * 0.012 * pulseIntensity);
    col += glowCol;
    if (strobe > 0.01) {
        float str = step(0.5, fract(TIME * 12.0 * strobe));
        col *= mix(1.0, str, strobe * 0.8);
    }
    float luma = max(col.r, max(col.g, col.b));
    gl_FragColor = vec4(col, clamp(luma * 1.5, 0.0, 1.0));
}