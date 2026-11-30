/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453123);
}

float voronoi(vec2 x, float time, float visc) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    float md = 8.0;
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.5 * sin(time * visc + 6.2831 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            md = min(md, d);
        } 
    }
    return sqrt(md);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.3;
    
    st *= fluidDensity * (1.0 + 0.1 * sin(t * 2.0) * audioPulse);

    vec2 q = vec2(0.0);
    q.x = voronoi(st + vec2(0.0, t * 0.15), t, viscosity);
    q.y = voronoi(st + vec2(1.3, 2.8 - t * 0.1), t, viscosity);

    vec2 r = vec2(0.0);
    r.x = voronoi(st + 2.0 * q + vec2(1.7, 9.2) + t * 0.08, t, viscosity);
    r.y = voronoi(st + 2.0 * q + vec2(8.3, 2.8) - t * 0.09, t, viscosity);

    float v = voronoi(st + 2.5 * r, t, viscosity);

    vec2 e = vec2(0.008, 0.0);
    float nx = voronoi(st + 2.5 * r + e.xy, t, viscosity) - v;
    float ny = voronoi(st + 2.5 * r + e.yx, t, viscosity) - v;
    vec3 n = normalize(vec3(-nx * 15.0, -ny * 15.0, 1.0));

    vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 0.7));
    float diff = max(dot(n, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * metallic;

    vec3 colBase = palette(v + hueShift + t * 0.05, 
                          vec3(0.5, 0.5, 0.5), 
                          vec3(0.5, 0.5, 0.5), 
                          vec3(1.0, 1.0, 1.0), 
                          vec3(0.0, 0.33, 0.67));

    float biolum = pow(clamp(1.0 - v, 0.0, 1.0), 3.0) * glowIntensity * (1.0 + 0.4 * audioPulse);
    vec3 col = colBase * (diff * 0.8 + 0.2) + vec3(spec) + colBase * biolum;

    float uvDist = length((gl_FragCoord.xy / RENDERSIZE.xy) - 0.5);
    col *= smoothstep(0.8, 0.2, uvDist);

    float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(col, luma);
}