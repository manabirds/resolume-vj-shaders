/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Liquid Chrome Metaballs with Neon Rim Lighting for Layer 4", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318530718 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318530718;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float radiusBoost = 0.25 + 0.15 * audioBoost;

    float phi = 0.0;
    vec2 grad = vec2(0.0);
    int count = int(uBlobCount + 0.5);

    for (int i = 0; i < 10; i++) {
        if (i >= count) break;
        float fi = float(i);
        float angle = fi * 1.25 + t * (0.5 + 0.1 * fi);
        float distOrbit = 0.35 + 0.1 * sin(fi * 2.0 + t);
        vec2 center = vec2(cos(angle), sin(angle)) * distOrbit;
        center += tCircle * 0.05 * sin(fi);
        
        vec2 d = uv - center;
        float r2 = dot(d, d);
        float eps = uSmoothness;
        float inv = radiusBoost / (r2 + eps);
        phi += inv;
        grad += -2.0 * d * (inv * inv);
    }

    float threshold = 2.5;
    float mask = smoothstep(threshold - 0.2, threshold + 0.2, phi);
    
    vec3 col = vec3(0.0);
    if (phi > 1.0) {
        vec3 normal = normalize(vec3(grad, 1.0));
        vec3 lightDir = normalize(vec3(0.5, 0.7, 0.8));
        vec3 viewDir = vec3(0.0, 0.0, 1.0);
        vec3 refl = reflect(-lightDir, normal);
        
        float spec = pow(max(dot(refl, viewDir), 0.0), 16.0);
        float diff = max(dot(normal, lightDir), 0.0);
        
        float palVal = length(grad) * 0.2 + TIME * 0.1;
        vec3 baseColor = cosinePalette(palVal, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
        col = baseColor * (diff * 0.5 + 0.5) + vec3(spec * uChromeContrast);
        
        float rim = 1.0 - max(dot(normal, viewDir), 0.0);
        col += vec3(0.0, 0.8, 1.0) * pow(rim, 3.0) * (1.0 + audioBoost * 2.0);
    } else {
        float bgVig = length(uv);
        col = vec3(0.02, 0.03, 0.06) * (1.0 - bgVig * 0.5);
        float rimGlow = smoothstep(threshold + 0.4, threshold, phi) * 0.5;
        col += vec3(0.1, 0.5, 0.9) * rimGlow;
    }

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
