/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.5, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    
    vec2 iso = vec2(uv.x - uv.y * 1.732, uv.x + uv.y * 1.732) * gridScale;
    vec2 id = floor(iso);
    vec2 f = fract(iso);
    
    float h = sin(id.x * 0.5 + id.y * 0.5 + t) * 0.5 + 0.5;
    float edge = smoothstep(0.05, 0.0, abs(f.x - 0.5)) + smoothstep(0.05, 0.0, abs(f.y - 0.5));
    
    vec3 sideShade = mix(vec3(0.1, 0.15, 0.2), vec3(0.4, 0.5, 0.6), h);
    vec3 col = sideShade + neonColor.rgb * (edge * edgeGlow * (h + 0.2));
    
    gl_FragColor = vec4(col, 1.0);
}
