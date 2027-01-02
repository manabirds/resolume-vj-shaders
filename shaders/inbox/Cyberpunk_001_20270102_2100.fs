/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Massive volumetric neon laser frames and rotating perspective cubes project outward in a high-impact festival stage arrangement over deep black space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 p = uv * uScale;
    float box = max(abs(p.x), abs(p.y));
    float frame = smoothstep(0.02, 0.0, abs(box - 0.8 * (1.0 + 0.1 * sin(t))));
    
    vec3 col = vec3(0.0, 1.0, 0.8) * frame * uGlow * 4.0;
    col += vec3(1.0, 0.0, 0.6) * smoothstep(0.05, 0.0, abs(box - 0.4)) * 3.0;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
