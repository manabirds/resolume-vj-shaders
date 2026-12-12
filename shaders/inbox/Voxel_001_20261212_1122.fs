/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec2 iso = vec2(uv.x * 1.732 - uv.y, uv.x * 1.732 + uv.y) * gridScale;
    vec2 id = floor(iso);
    vec2 f = fract(iso);
    
    float h = sin(id.x * 0.4 + id.y * 0.4 + t) * waveHeight;
    float face = 0.3;
    if(f.x > f.y) face = 0.6;
    if(f.x + f.y > 1.0) face = 0.9;
    
    float edge = smoothstep(0.04, 0.0, min(f.x, min(f.y, min(1.0 - f.x, 1.0 - f.y))));
    
    vec3 baseColor = hsv2rgb(vec3(fract(hueShift + h * 0.2), 0.85, face));
    vec3 col = baseColor * (0.4 + h * 0.3) + neonColor.rgb * edge * edgeGlow;
    col *= (1.0 + audioBass * 0.4);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
