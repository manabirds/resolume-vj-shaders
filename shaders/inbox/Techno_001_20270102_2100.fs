/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Massive brushed-metal industrial gate pillars loom in heavy orthographic perspective, catching sharp specular glints from an orbiting neon point light source.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uSpecular", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 p = uv * uScale;
    p.y += sin(t * 0.5) * 0.2;
    
    float grid = abs(sin(p.x * 3.14159) * cos(p.y * 3.14159));
    float gate = smoothstep(0.1, 0.15, abs(uv.x) - 0.3);
    
    vec3 metal = vec3(0.15, 0.18, 0.22) * (1.0 - grid * 0.5);
    vec3 neon = vec3(1.0, 0.2, 0.4) * pow(grid, 4.0) * uSpecular * 4.0;
    
    vec3 col = mix(metal, neon, gate + pow(grid, 8.0));
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
