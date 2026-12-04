/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite Sacred Geometry Mandala Tunnel with Luminous Lattice",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "latticeScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

float map(vec3 p) {
    p.xy *= rot(p.z * 0.15 * twist);
    float r = length(p.xy);
    float a = atan(p.y, p.x);
    float sector = 6.283185 / symmetry;
    a = mod(a + sector * 0.5, sector) - sector * 0.5;
    vec2 q = vec2(cos(a), sin(a)) * r;
    q.x -= 2.6;
    
    // Repetition along Z
    float zCell = 2.0;
    float zId = floor(p.z / zCell);
    p.z = mod(p.z, zCell) - zCell * 0.5;
    
    // Rotate inner geometry
    q *= rot(zId * 0.4 + TIME * speed * 0.3);
    
    // Geometric frame structure (Torus / ring lattice)
    float d1 = length(vec2(length(q) - 0.7 * latticeScale, p.z)) - 0.04;
    float d2 = length(vec2(abs(q.x) + abs(q.y) - 0.9 * latticeScale, p.z)) - 0.035;
    
    // Inner floating geometric bead
    float d3 = length(vec3(q, p.z)) - 0.12;
    
    return min(min(d1, d2), d3);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * speed;
    float pulse = sin(TIME * pulseSpeed * 2.0) * 0.15 + 0.85;
    
    // Camera setup - strictly looking down z axis while keeping origin clear (tube corridor)
    vec3 ro = vec3(0.0, 0.0, t * 3.0);
    vec3 rd = normalize(vec3(uv * rot(t * 0.1), 1.0));
    
    // Raymarch with depth-based luminescence accumulation
    float dist = 0.0;
    vec3 col = vec3(0.015, 0.018, 0.025); // Deep dark space background
    float glow = 0.0;
    float minD = 1e5;
    
    for (int i = 0; i < 38; i++) {
        vec3 pos = ro + rd * dist;
        float d = map(pos);
        d = max(abs(d), 0.008 * complexity);
        glow += exp(-d * 9.0) / (1.0 + dist * 0.45);
        minD = min(minD, d);
        dist += d * 0.65;
        if (dist > 28.0) break;
    }
    
    // Color generation based on depth & ray angle
    vec3 baseCol = palette(dist * 0.04 + t * 0.1);
    vec3 highlightCol = palette(dist * 0.08 + 0.35);
    
    col += baseCol * glow * glowIntensity * 0.28 * pulse;
    col += highlightCol * (1.0 / (1.0 + minD * 40.0)) * 0.6;
    
    // Soft radial vignette to preserve darkness at extremes and negative space
    float vignette = smoothstep(1.4, 0.2, length(uv));
    col *= vignette;
    
    // Soft highlight compression preventing harsh whiteouts
    col = col / (1.0 + col * 0.85);
    
    gl_FragColor = vec4(col, 1.0);
}