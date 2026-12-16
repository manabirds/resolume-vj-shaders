/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred geometry kaleidoscopic mandala wireframe overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mandalaColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] },
    { "NAME": "goldAccent", "TYPE": "color", "DEFAULT": [1.0, 0.75, 0.2, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    t += phase * 6.2831853 * 0.25;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Kaleidoscopic symmetry folding
    float sector = 6.2831853 / symmetryFold;
    a = abs(mod(a + sector * 0.5, sector) - sector * 0.5) + t * 0.2;
    
    vec2 foldUv = vec2(cos(a), sin(a)) * r;
    
    // Multi-ring concentric sacred circles
    float circles = sin(r * ringDensity * 12.0 - t * 4.0);
    float wireCircles = 0.008 / (abs(circles) + 0.015);
    
    // Starflower petal geometry
    float petal = abs(foldUv.x - sin(foldUv.y * 14.0 + t * 2.0) * 0.08);
    float wirePetal = 0.006 / (petal + 0.012);
    
    float pulse = 1.0 + audioBass * 0.6;
    vec3 col = (wireCircles * mandalaColor.rgb + wirePetal * goldAccent.rgb) * pulse;
    col *= smoothstep(0.48, 0.35, r) * smoothstep(0.02, 0.08, r);
    col *= glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
