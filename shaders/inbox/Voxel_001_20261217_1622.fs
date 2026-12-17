/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    
    vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * uGridScale;
    vec2 id = floor(iso);
    vec2 f = fract(iso);
    
    float wave = sin(id.x * 0.3 + id.y * 0.3 + t);
    float edge = smoothstep(0.05, 0.0, min(f.x, min(f.y, min(1.0 - f.x, 1.0 - f.y))));
    
    vec3 faceCol = vec3(0.05, 0.08, 0.12) * (1.5 + wave);
    vec3 edgeCol = (0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + id.x * 0.2 + hueShift * 6.28)) * uEdgeGlow;
    
    vec3 col = mix(faceCol, edgeCol, edge);
    gl_FragColor = vec4(col, 1.0);
}
