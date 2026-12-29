/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial multi-axis gimbal astrolabe with 2.5D analytical SDF surface normals, orbiting 3D point light, Fresnel rims, degree ticks, and open center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }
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

float ringField(vec2 p, float radius, float thickness, float tiltX, float tiltY, float spin, out float angOut) {
    vec3 q = vec3(p, 0.0);
    q.xy = rot2(spin) * q.xy;
    q.yz = rot2(tiltX) * q.yz;
    q.xz = rot2(tiltY) * q.xz;
    float r = length(q.xy);
    angOut = atan(q.y, q.x);
    return abs(r - radius) - thickness;
}

vec3 acesApprox(vec3 x) {
    x *= 0.65;
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioReact;
    float med = shapedFft(audioMed) * uAudioReact;
    float high = shapedFft(audioHigh) * uAudioReact;

    float t8 = fract(TIME * 0.125) * TAU;
    float anim = t8 + TIME * uSpeed * 0.45;
    float entropy = fract(sin(dot(RENDERSIZE.xy, vec2(12.9898, 78.233))) * 43758.5453);

    float rScreen = length(uv);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.045, rScreen);

    vec3 lightPos = vec3(0.85 * cos(t8), 0.85 * sin(t8), 0.75);
    vec3 viewDir = normalize(vec3(-uv * 0.35, 1.0));

    vec3 accum = vec3(0.0);
    const int RINGS = 5;
    for (int i = 0; i < RINGS; i++) {
        float fi = float(i);
        float radius = gap + 0.075 + fi * 0.082 + 0.02 * bass * sin(fi + t8);
        float thick = 0.011 + 0.003 * mod(fi, 2.0);
        float tiltX = 0.28 * sin(anim * (0.5 + 0.15 * fi) + fi * 1.2 + entropy);
        float tiltY = 0.28 * cos(anim * (0.4 + 0.12 * fi) - fi * 0.9);
        float spin = anim * (0.6 - 0.25 * mod(fi, 2.0)) + med * (0.7 + 0.2 * fi);

        float ang;
        float sdf = ringField(uv, radius, thick, tiltX, tiltY, spin, ang);
        float aa = max(fwidth(sdf), 0.0018);

        float eps = 0.004;
        float angDummy;
        float dx = ringField(uv + vec2(eps, 0.0), radius, thick, tiltX, tiltY, spin, angDummy) - sdf;
        float dy = ringField(uv + vec2(0.0, eps), radius, thick, tiltX, tiltY, spin, angDummy) - sdf;
        vec3 normal = normalize(vec3(dx, dy, eps * 1.8));

        vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
        float diff = max(dot(normal, lDir), 0.0);
        vec3 halfV = normalize(lDir + viewDir);
        float spec = pow(max(dot(normal, halfV), 0.0), 28.0);
        float fresnel = pow(clamp(1.0 - max(dot(normal, viewDir), 0.0), 0.0, 1.0), 3.0);

        float bodyMask = 1.0 - smoothstep(-aa, aa, sdf);
        float rimGlow = exp(-max(sdf, 0.0) * 55.0) * (0.4 + 0.6 * uGlow);

        float tickCount = 24.0 + fi * 12.0 + floor(entropy * 6.0) * 2.0;
        float tickWave = abs(sin(ang * tickCount * 0.5));
        float tickMask = smoothstep(0.92, 0.99, tickWave) * (1.0 - smoothstep(0.0, 0.025 + aa, abs(sdf - 0.018)));

        float arcPulse = smoothstep(0.55, 0.98, cos(ang * 2.0 - t8 * 2.0 - med * 2.5 + fi));
        float starNeedle = exp(-abs(mod(ang + PI, TAU / 3.0) - PI / 3.0) * 35.0) * smoothstep(0.035, 0.0, abs(sdf)) * (0.4 + 1.2 * high);

        vec3 brass = vec3(0.95, 0.76, 0.42);
        vec3 cyanRim = vec3(0.24, 0.86, 1.0);
        vec3 metal = brass * (0.28 + 0.75 * diff) + vec3(1.0, 0.94, 0.82) * spec * 1.35 + cyanRim * fresnel * 0.95;

        accum += metal * bodyMask + cyanRim * (rimGlow * arcPulse + tickMask * 0.85) + vec3(1.0, 0.9, 0.7) * starNeedle;
    }

    vec3 col = accum * uExposure * safeMask;
    col = acesApprox(col * 1.25);
    col = (1.0 - exp(-col * 1.3));

    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
