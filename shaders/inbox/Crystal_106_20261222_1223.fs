/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal Facets",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, vec2 tCirc) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mr;
    float md = 8.0;
    vec2 mg;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.4 * sin(6.2831853 * o + tCirc.xy);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    return vec3(sqrt(md), mr);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    vec3 v = voronoi(p, tCirc);
    vec2 normal2d = normalize(v.yz + vec2(1e-4));
    
    vec3 lightDir = normalize(vec3(tCirc.x * 0.8, tCirc.y * 0.8, 1.0));
    vec3 norm = normalize(vec3(normal2d * 0.7, 0.7));
    float spec = pow(max(dot(norm, lightDir), 0.0), specularPower);
    
    // Chromatic dispersion through facet angles
    float rD = sin(v.x * 12.0 + dispersion * 10.0 + t);
    float gD = sin(v.x * 12.0 + t);
    float bD = sin(v.x * 12.0 - dispersion * 10.0 + t);
    
    vec3 gemBase = vec3(0.5 + 0.5 * cos(6.283 * (hueShift + vec3(0.0, 0.33, 0.67))));
    vec3 color = gemBase * (0.2 + 0.8 * vec3(rD * rD, gD * gD, bD * bD));
    
    // Edge caustics
    float edge = smoothstep(0.0, 0.15, v.x);
    color += (1.0 - edge) * vec3(0.8, 0.9, 1.0) * glowIntensity;
    color += spec * (1.2 + audioHigh * 0.8);
    
    color *= smoothstep(1.3, 0.2, length(uv));
    gl_FragColor = vec4(color, 1.0);
}
