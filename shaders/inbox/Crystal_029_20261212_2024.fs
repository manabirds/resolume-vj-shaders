/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "sparkleGain", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.6, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 x, vec2 tCircle) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.4 * sin(6.2831853 * o + vec2(tCircle.x, tCircle.y));
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    return vec3(sqrt(md), normalize(mr + 0.001));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    vec2 p = uv * facetScale;
    vec3 v = voronoiFacets(p, tCircle);
    vec3 N = normalize(vec3(v.yz, 0.4));
    vec3 L = normalize(vec3(tCircle.x * 0.9, tCircle.y * 0.9, 0.8));
    
    // RGB Chromatic Dispersion calculation
    vec3 col = vec3(0.0);
    for (int i = 0; i < 3; i++) {
        float shift = float(i - 1) * dispersion;
        vec3 refN = normalize(N + vec3(shift, -shift, 0.0));
        vec3 H = normalize(L + vec3(0.0, 0.0, 1.0));
        float spec = pow(max(dot(refN, H), 0.0), 36.0) * sparkleGain;
        float edge = smoothstep(0.04, 0.0, abs(v.x - 0.35));
        
        if (i == 0) col.r += spec + edge * 0.8;
        if (i == 1) col.g += spec + edge * 0.8;
        if (i == 2) col.b += spec + edge * 0.8;
    }
    
    col *= gemColor.rgb * (1.2 + beat * 0.8);
    col += gemColor.rgb * (0.015 / (v.x + 0.02)) * glowIntensity * 0.6;
    
    // Mask diamond bounds for overlay cleanliness
    float bound = smoothstep(1.3, 0.6, length(uv));
    col *= bound;
    
    if (hueShift > 0.001) {
        float a = hueShift * 6.2831853;
        mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                   mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) * cos(a) +
                   mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203) * sin(a);
        col = clamp(rot * col, 0.0, 3.0);
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
