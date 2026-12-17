/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlowEdge", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioFFT + audioBass, 0.0, 1.0), 2.5);
    
    // 2.5D Isometric Transform
    vec2 iso = vec2(uv.x - uv.y, (uv.x + uv.y) * 0.5) * uGridScale;
    vec2 id = floor(iso);
    vec2 p = fract(iso) - 0.5;
    
    float h = sin(id.x * 0.3 + id.y * 0.3 + t) * (uWaveHeight + audio * 0.3);
    float d = length(p);
    
    vec3 topColor = vec3(0.1, 0.1, 0.15);
    vec3 sideColor = vec3(0.02, 0.02, 0.05);
    vec3 edgeColor = mix(vec3(0.0, 1.0, 0.8), vec3(1.0, 0.0, 0.5), sin(id.x + t) * 0.5 + 0.5);
    
    float edge = smoothstep(0.45, 0.48, max(abs(p.x), abs(p.y)));
    vec3 col = mix(sideColor, topColor, h + 0.5);
    col += edgeColor * edge * uGlowEdge;
    
    gl_FragColor = vec4(col, 1.0);
}
