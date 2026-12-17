/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
#define PI 3.14159265

vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 p, float t) {
    vec2 n = floor(p);
    vec2 f = fract(p);
    float md = 8.0;
    vec2 mg = vec2(0.0);
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mg = r;
            }
        }
    }
    return vec3(mg, sqrt(md));
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (2.0 * PI / 8.0) + phase * 6.2831853 * 0.1;
    
    // Center vignette mask for clean Layer 3 blending
    float mask = smoothstep(0.85, 0.2, length(uv));
    
    vec2 p = uv * scale;
    vec3 v = voronoi(p, loopT);
    vec2 grad = v.xy;
    vec3 N = normalize(vec3(-grad * 2.0, 0.7));
    
    vec3 L = normalize(vec3(cos(loopT), sin(loopT), 1.2));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    
    // Chromatic dispersion refract split
    float ndotl = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 40.0) * specularGain;
    float caustic = pow(1.0 - clamp(v.z * 1.4, 0.0, 1.0), 3.0) * (1.0 + 1.5 * audioHigh);
    
    vec3 col = vec3(0.0);
    for (int k = 0; k < 3; k++) {
        float shift = float(k - 1) * dispersion * 0.12;
        vec3 vShift = voronoi(p + N.xy * shift, loopT);
        col[k] = pow(clamp(1.0 - vShift.z, 0.0, 1.0), 2.2) * 1.2;
    }
    
    vec3 tint = gemColor.rgb;
    tint = hsv2rgb(vec3(fract(hueShift + 0.55), 0.75, 1.0));
    
    col = col * tint * (ndotl + 0.25) + vec3(spec) + caustic * gemColor.rgb * 0.8;
    col *= mask;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
