/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred geometry kaleidoscopic mandala tunnel with luminous depth.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.1, 0.7, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

float sdPoly(vec2 p, float r, int n) {
    float an = PI / float(n);
    float he = an;
    float a = atan(p.x, p.y) + an;
    float f = floor(a / (2.0 * an));
    a -= f * 2.0 * an + an;
    return length(p) * cos(a) - r;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.4 + phase * 0.5;
    
    // Audio pulse dynamics
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioGlow = audioVolume * 0.5 + audioBass * 0.8;
    
    // Polar Coordinates for Infinite Tunnel
    float r = length(st) * tunnelScale;
    float a = atan(st.y, st.x);
    
    // Camera safety: keep center crisp & empty inside, start depth projection
    float z = 1.0 / (r + 0.08);
    vec2 uv = vec2(a / (2.0 * PI) * complexity, z + t);
    
    // Twist tunnel along depth
    uv.x += sin(z * 0.2 + t) * twist;
    
    // Kaleidoscopic fold
    uv.x = abs(fract(uv.x) - 0.5);
    
    // Sacred Geometry Layers
    vec2 grid = fract(uv * 2.0) - 0.5;
    grid.xy *= rot(t * 0.2 + z * 0.1);
    
    float d1 = abs(sdPoly(grid, 0.35, 6)) - 0.02;
    float d2 = abs(length(grid) - 0.25) - 0.015;
    float d3 = abs(sdPoly(grid * rot(PI / 4.0), 0.2, 4)) - 0.01;
    
    float sceneD = min(d1, min(d2, d3));
    
    // Soft glowing lines & volumetric depth fog
    float glow = 0.012 / (abs(sceneD) + 0.003);
    glow *= smoothstep(0.0, 0.8, r); // Keep central focal point elegant
    
    // Color synthesis
    vec3 baseCol = mix(coreColor.rgb, accentColor.rgb, sin(z * 0.5 + t) * 0.5 + 0.5);
    vec3 pal = palette(z * 0.1 + t * 0.2);
    
    vec3 finalCol = mix(baseCol, pal, 0.5) * glow * glowIntensity;
    finalCol *= (1.0 + beat * 0.6 + audioGlow);
    
    // Fog fade to dark space depth
    float fog = exp(-z * 0.08);
    finalCol *= fog;
    
    // Soft bloom tone mapping
    finalCol = finalCol / (1.0 + finalCol * 0.5);
    
    gl_FragColor = vec4(finalCol, 1.0);
}