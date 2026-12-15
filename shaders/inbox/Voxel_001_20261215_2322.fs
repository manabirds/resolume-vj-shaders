/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 35.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * gridScale;
    vec2 s = vec2(1.7320508, 1.0);
    vec2 a = mod(p, s) - s * 0.5;
    vec2 b = mod(p + s * 0.5, s) - s * 0.5;
    vec2 g = dot(a, a) < dot(b, b) ? a : b;
    vec2 id = p - g;
    
    float wave = sin(dot(id, tCircle * 0.3) + t) * waveHeight + (audioBass * 0.4);
    float dist = length(g);
    
    vec3 col = vec3(0.01);
    float edge = smoothstep(0.48, 0.45, dist);
    float inner = smoothstep(0.42, 0.38, dist);
    
    vec3 baseCol = hsv2rgb(vec3(fract(hueShift + wave * 0.2), 0.8, 1.0)) * neonColor.rgb;
    
    float face = step(0.0, g.y) * step(abs(g.x), g.y * 1.732);
    float side = step(0.0, g.x);
    vec3 shade = vec3(0.15) + vec3(0.25) * face + vec3(0.4) * side;
    
    col = mix(col, baseCol * shade, edge);
    col += baseCol * (1.0 - inner) * edge * glowIntensity;
    col += baseCol * pow(clamp(1.0 - dist * 2.0, 0.0, 1.0), 3.0) * (0.5 + 0.5 * sin(phase * 6.2831853));
    
    gl_FragColor = vec4(col, 1.0);
}
