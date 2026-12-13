/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "fluidViscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "colorCycle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67);
    return a + b * cos(6.2831853 * (c * t + d + hueShift));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 q = uv * warpScale;
    float bassMod = 1.0 + 0.35 * audioBass;
    
    for (float i = 1.0; i < 5.0; i++) {
        vec2 circT = vec2(cos(t * 0.8 + i * 1.5), sin(t * 0.8 + i * 1.5));
        q.x += (0.35 / i) * sin(i * fluidViscosity * q.y + circT.x + phase * 1.5) * bassMod;
        q.y += (0.35 / i) * cos(i * fluidViscosity * q.x + circT.y) * bassMod;
    }
    
    float val = sin(q.x + q.y) * 0.5 + 0.5;
    float swirl = length(q) * 0.15;
    vec3 col = palette(val * colorCycle + swirl + t * 0.1);
    
    float lines = abs(fract(val * 4.0) - 0.5);
    col += vec3(pow(1.0 - lines, 5.0)) * 0.45 * glowIntensity;
    
    col *= (0.8 + 0.3 * audioMed);
    gl_FragColor = vec4(col, 1.0);
}
