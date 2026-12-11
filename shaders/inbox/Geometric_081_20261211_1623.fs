/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "lineThickness", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowAmount", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "baseColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.25;
  
  // Kaleidoscopic Angular Fold
  float fold = 6.2831853 / symmetryFold;
  a = abs(mod(a, fold) - fold * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 finalCol = vec3(0.0);
  
  // Concentric Sacred Rings & Star Polygons
  for(float i = 1.0; i <= 10.0; i += 1.0) {
    if (i > tunnelDepth) break;
    float rad = i * 0.09 + beat * 0.02 * sin(i + t);
    float poly = abs(p.x * cos(i * 0.5) + p.y * sin(i * 0.5)) - rad;
    float circle = abs(r - rad);
    float shape = min(abs(poly), circle);
    
    float beam = (lineThickness / (shape + lineThickness * 0.8));
    vec3 c = hsv2rgb(vec3(fract(i * 0.12 + hueShift + t * 0.1), 0.8, 1.0));
    finalCol += c * beam * (0.6 / i) * glowAmount;
  }
  
  // Central sacred blossom
  float blossom = abs(sin(a * 6.0 + t) * 0.15 - r);
  finalCol += baseColor.rgb * (0.006 / (blossom + 0.008)) * glowAmount;
  
  finalCol *= smoothstep(1.3, 0.2, r);
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
