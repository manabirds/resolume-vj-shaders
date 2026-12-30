/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Liquid chrome metaballs merge and separate across the full 4K frame under analytic normal-mapped specular lighting and neon rim highlights.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
const int MAX_BLOBS = 10;

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float rScale = 0.22 + 0.12 * audio;

    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);

    for (int i = 0; i < MAX_BLOBS; i++) {
        if (i >= count) break;
        float fi = float(i);
        float ang = fi * 1.256637 + t * (0.5 + 0.1 * fi);
        float rad = 0.32 + 0.15 * sin(t * 0.7 + fi);
        vec2 center = vec2(cos(ang), sin(ang)) * rad;
        vec2 d = uv - center;
        float distSq = dot(d, d) + 0.001;
        float r2 = rScale * rScale;
        phi += r2 / distSq;
        grad += -2.0 * r2 * d / (distSq * distSq);
    }

    float threshold = 2.4 / max(uSmoothness, 0.05);
    float val = phi - threshold;
    float aa = fwidth(val);
    float mask = smoothstep(-aa, aa, val);

    vec3 col = vec3(0.02);
    if (val > 0.0) {
        vec3 normal = normalize(vec3(grad, -0.6));
        vec3 lightDir = normalize(vec3(0.5, 0.7, 0.8));
        float ndl = max(dot(normal, lightDir), 0.0);
        vec3 viewDir = vec3(0.0, 0.0, 1.0);
        vec3 halfDir = normalize(lightDir + viewDir);
        float spec = pow(max(dot(normal, halfDir), 0.0), 32.0) * uChromeContrast;
        vec3 refl = reflect(-viewDir, normal);
        vec3 baseColor = cosinePalette(refl.x * 0.5 + 0.5, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
        col = baseColor * (ndl * 0.7 + 0.3) + vec3(spec);
        float rim = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
        col += rim * vec3(0.0, 0.8, 1.0) * (0.8 + 1.5 * audio);
    } else {
        float rimGlow = exp(val * 4.0) * (0.2 + 0.8 * audio);
        col += rimGlow * vec3(0.0, 0.4, 0.8);
    }

    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
