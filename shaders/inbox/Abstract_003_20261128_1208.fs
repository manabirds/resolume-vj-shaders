/*{
  "DESCRIPTION": "Bioluminescent organic ferrofluid visual loop",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidSpike", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash(vec3 p) {
    p = fract(p * vec3(443.897, 397.297, 491.187));
    p += dot(p, p.yxz + 19.19);
    return fract((p.x + p.y) * p.z);
}

float noise(vec3 p) {
    vec3 i = floor(p);
    vec3 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(hash(i + vec3(0,0,0)), hash(i + vec3(1,0,0)), f.x),
                   mix(hash(i + vec3(0,1,0)), hash(i + vec3(1,1,0)), f.x), f.y),
               mix(mix(hash(i + vec3(0,0,1)), hash(i + vec3(1,0,1)), f.x),
                   mix(hash(i + vec3(0,1,1)), hash(i + vec3(1,1,1)), f.x), f.y), f.z);
}

float map(vec3 p, float t) {
    vec3 q = p * complexity;
    float n = noise(q + vec3(0.0, t * 0.4, t * 0.2));
    float spike = sin(q.x * 3.0 + t) * cos(q.y * 3.0 + t * 0.7) * sin(q.z * 3.0) * 0.25 * fluidSpike;
    float d = length(p) - (1.1 + pulse * 0.25) + n * 0.5 * fluidSpike + spike;
    return d * 0.5;
}

vec3 calcNormal(vec3 p, float t) {
    vec2 e = vec2(0.003, 0.0);
    return normalize(vec3(
        map(p + e.xyy, t) - map(p - e.xyy, t),
        map(p + e.yxy, t) - map(p - e.yxy, t),
        map(p + e.yyx, t) - map(p - e.yyx, t)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;

    vec3 ro = vec3(0.0, 0.0, -3.2);
    vec3 rd = normalize(vec3(uv, 1.2));

    float dO = 0.0;
    float glow = 0.0;
    vec3 p = ro;
    bool hit = false;

    for (int i = 0; i < 48; i++) {
        p = ro + rd * dO;
        float dS = map(p, t);
        glow += 0.02 / (abs(dS) + 0.04);
        if (abs(dS) < 0.002) {
            hit = true;
            break;
        }
        if (dO > 6.0) break;
        dO += dS;
    }

    vec3 col = vec3(0.0);
    vec3 biolumBase = hsv2rgb(vec3(fract(hueShift + 0.5), 0.8, 1.0));
    vec3 biolumGlow = hsv2rgb(vec3(fract(hueShift + 0.15), 0.95, 1.0));

    if (hit) {
        vec3 N = calcNormal(p, t);
        vec3 L = normalize(vec3(1.0, 2.0, -2.0));
        vec3 V = -rd;
        vec3 H = normalize(L + V);

        float diff = max(dot(N, L), 0.0);
        float spec = pow(max(dot(N, H), 0.0), 32.0 * metallic + 8.0);
        float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);

        vec3 darkLiquid = vec3(0.02, 0.03, 0.05) * (1.0 - metallic * 0.5);
        vec3 specCol = mix(vec3(1.0), biolumBase, 0.4) * spec * (0.8 + metallic * 1.5);
        vec3 rimCol = biolumBase * rim * (1.5 + glowIntensity);

        col = darkLiquid + diff * vec3(0.1, 0.12, 0.15) + specCol + rimCol;
    }

    col += biolumGlow * glow * 0.03 * glowIntensity;
    float alpha = clamp(length(col) * 0.8, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}