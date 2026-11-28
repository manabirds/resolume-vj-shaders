/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "LABEL": "Bioluminescent Ferrofluid",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "biolumGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "pulseIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float map(vec3 p, float t, float density, float visc, float dist) {
    vec3 q = p;
    q.xy *= rot(t * 0.1 * visc);
    q.xz *= rot(t * 0.15 * visc);
    float d1 = length(p) - 1.25;
    float spikes = sin(q.x * density + t) * sin(q.y * density + t * 1.3) * sin(q.z * density + t * 0.7) * dist;
    float g = dot(sin(q * density), cos(q.yzx * density)) * 0.15 * dist;
    return d1 + spikes + g;
}

vec3 getNormal(vec3 p, float t, float density, float visc, float dist) {
    vec2 e = vec2(0.003, 0.0);
    return normalize(vec3(
        map(p + e.xyy, t, density, visc, dist) - map(p - e.xyy, t, density, visc, dist),
        map(p + e.yxy, t, density, visc, dist) - map(p - e.yxy, t, density, visc, dist),
        map(p + e.yyx, t, density, visc, dist) - map(p - e.yyx, t, density, visc, dist)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    vec3 ro = vec3(0.0, 0.0, -3.2);
    vec3 rd = normalize(vec3(uv, 1.3));
    float tMat = 0.0;
    float accGlow = 0.0;
    for (int i = 0; i < 48; i++) {
        vec3 p = ro + rd * tMat;
        float d = map(p, t, fluidDensity, viscosity, distortion);
        accGlow += exp(-abs(d) * 5.0);
        if (abs(d) < 0.002 || tMat > 6.0) break;
        tMat += d * 0.55;
    }
    vec3 col = vec3(0.01, 0.02, 0.04);
    if (tMat < 6.0) {
        vec3 p = ro + rd * tMat;
        vec3 n = getNormal(p, t, fluidDensity, viscosity, distortion);
        vec3 lightDir = normalize(vec3(1.0, 2.0, -2.0));
        vec3 viewDir = -rd;
        vec3 refDir = reflect(-lightDir, n);
        float diff = max(dot(n, lightDir), 0.0);
        float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), 3.0);
        float spec = pow(max(dot(refDir, viewDir), 0.0), 32.0);
        vec3 baseCol = mix(vec3(0.04, 0.06, 0.08), vec3(0.3, 0.35, 0.4), fresnel);
        col = baseCol * (diff * 0.8 + 0.2) + vec3(spec * 0.8);
        vec3 bioHue = hsv2rgb(vec3(fract(0.55 + hueShift + t * 0.02 + p.z * 0.1), 0.85, 1.0));
        col += bioHue * (fresnel + 0.3) * (sin(p.x * 4.0 + t * 2.0 * pulseIntensity) * 0.5 + 0.5) * 0.6;
    }
    vec3 bioVol = hsv2rgb(vec3(fract(0.5 + hueShift), 0.85, 1.0));
    col += bioVol * (accGlow * 0.016 * biolumGlow);
    col *= 1.0 - length(uv * 0.4);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, clamp(luma, 0.0, 1.0));
}