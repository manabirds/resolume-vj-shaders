/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Full-frame glossy liquid-chrome metaballs and neon rim lighting with analytical normals and audio-reactive glow.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
const float TWO_PI = 6.28318530718;

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(TWO_PI * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    vec2 tCircle = vec2(cos(t), sin(t));

    float phi = 0.0;
    vec2 grad = vec2(0.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    for(int i = 0; i < 10; i++) {
        if(float(i) < uBlobCount) {
            float fi = float(i) + 1.0;
            float angle = fi * 1.25 + tCircle.x * 0.5;
            float radius = 0.25 + 0.1 * sin(fi * 2.1 + tCircle.y);
            vec2 center = vec2(radius * cos(angle), radius * sin(angle));
            vec2 d = uv - center;
            float distSq = dot(d, d) + 0.001;
            float r_i = 0.08 + 0.02 * audioBoost;
            float term = (r_i * r_i) / distSq;
            phi += term;
            grad -= 2.0 * term * d / distSq;
        }
    }

    vec3 col = vec3(0.0);
    float threshold = 1.0 / (uSmoothness * uSmoothness);

    if(phi > threshold) {
        vec3 normal = normalize(vec3(grad, 0.4));
        vec3 lightDir = normalize(vec3(0.5, 0.7, 0.8));
        float diff = max(dot(normal, lightDir), 0.0);
        vec3 viewDir = vec3(0.0, 0.0, 1.0);
        vec3 refl = reflect(-lightDir, normal);
        float spec = pow(max(dot(refl, viewDir), 0.0), 16.0) * uChromeContrast;
        
        vec3 palette = cosinePalette(phi * 0.1 + t * 0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
        col = palette * (diff + 0.2) + vec3(0.8, 0.9, 1.0) * spec;
        
        float rim = 1.0 - max(dot(normal, viewDir), 0.0);
        col += vec3(0.0, 0.8, 1.0) * pow(rim, 3.0);
    } else {
        col = vec3(0.02, 0.03, 0.06) * (1.0 - length(uv));
    }

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
