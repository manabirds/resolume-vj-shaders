/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Minimalist brutalist architecture grid with stark high-contrast lighting.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "structureHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fogDensity", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p) {
    p.z += TIME * speed * 2.0;
    vec3 grid = vec3(2.5 / gridDensity);
    vec3 q = mod(p, grid) - 0.5 * grid;
    float box = max(abs(q.x) - 0.4, max(abs(q.y) - structureHeight, abs(q.z) - 0.4));
    float pillar = max(abs(q.x) - 0.15, abs(q.z) - 0.15);
    return min(box, pillar);
}

vec3 calcNormal(vec3 p) {
    vec2 e = vec2(0.001, 0.0);
    return normalize(vec3(
        map(p + e.xyy) - map(p - e.xyy),
        map(p + e.yxy) - map(p - e.yxy),
        map(p + e.yyx) - map(p - e.yyx)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    vec3 ro = vec3(uv * 3.0, -2.0);
    vec3 rd = normalize(vec3(uv * 0.5, 1.0));
    
    float t = 0.0;
    for(int i = 0; i < 48; i++) {
        vec3 p = ro + rd * t;
        float d = map(p);
        if(d < 0.002 || t > 20.0) break;
        t += d;
    }
    
    vec3 col = vec3(0.02);
    if(t < 20.0) {
        vec3 p = ro + rd * t;
        vec3 n = calcNormal(p);
        vec3 lightDir = normalize(vec3(0.5, 1.0, -0.5));
        float diff = max(dot(n, lightDir), 0.0);
        float ao = clamp(t / 10.0, 0.2, 1.0);
        
        float val = pow(diff, contrast) * ao;
        col = vec3(val);
        
        if(hueShift > 0.01) {
            vec3 accent = hsv2rgb(vec3(hueShift, 0.8, 1.0));
            col = mix(col, col * accent * 1.5, 0.5);
        }
    }
    
    col = mix(col, vec3(0.01), 1.0 - exp(-t * fogDensity));
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}