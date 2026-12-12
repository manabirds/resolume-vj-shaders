/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453);
}

float voronoi(vec2 p, vec2 tC, out vec2 norm) {
    vec2 n = floor(p);
    vec2 f = fract(p);
    float md = 8.0;
    vec2 mNorm = vec2(0.0);
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.5 * sin(tC.x + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if(d < md) {
                md = d;
                mNorm = r;
            }
        }
    }
    norm = normalize(mNorm + 0.001);
    return sqrt(md);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 normR, normG, normB;
    float dR = voronoi(uv * facetScale + dispersion, tCircle, normR);
    float dG = voronoi(uv * facetScale, tCircle, normG);
    float dB = voronoi(uv * facetScale - dispersion, tCircle, normB);
    
    vec3 lightDir = normalize(vec3(tCircle.x, tCircle.y, 1.0));
    float specR = pow(max(dot(reflect(-lightDir, vec3(normR, 1.0)), vec3(0,0,1)), 0.0), 16.0);
    float specG = pow(max(dot(reflect(-lightDir, vec3(normG, 1.0)), vec3(0,0,1)), 0.0), 16.0);
    float specB = pow(max(dot(reflect(-lightDir, vec3(normB, 1.0)), vec3(0,0,1)), 0.0), 16.0);
    
    vec3 col = vec3(
        (1.0 - dR) * gemColor.r + specR * sparkleGlow,
        (1.0 - dG) * gemColor.g + specG * sparkleGlow,
        (1.0 - dB) * gemColor.b + specB * sparkleGlow
    );
    
    col *= (0.8 + 0.4 * sin(t + uv.x * 5.0));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
