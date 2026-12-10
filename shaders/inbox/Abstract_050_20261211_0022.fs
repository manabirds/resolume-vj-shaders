/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "warpIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.1, "MAX": 4.0 },
    { "NAME": "colorSeparation", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.95, 0.1, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float fbm(vec2 p) {
  float t = TIME * speed * 0.4;
  float f = 0.0;
  f += 0.5000 * sin(p.x * 2.0 + p.y * 3.0 + t);
  p = p * 2.02;
  f += 0.2500 * cos(p.y * 3.0 - p.x * 2.0 - t * 1.3);
  p = p * 2.03;
  f += 0.1250 * sin(p.x * 4.0 + p.y * 2.0 + t * 0.7);
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= zoom;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);
  
  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  
  // Domain warping plasma vortex
  vec2 q = vec2(fbm(uv + vec2(0.0, 0.0)), fbm(uv + vec2(5.2, 1.3)));
  vec2 r_warp = vec2(fbm(uv + warpIntensity * q + vec2(1.7 - angle * 0.2, 9.2 + TIME * speed * 0.2)),
                     fbm(uv + warpIntensity * q + vec2(8.3 + angle * 0.3, 2.8)));
                     
  float f = fbm(uv + r_warp * (1.0 + beat * 0.2));
  
  // Dynamic neon palette generation
  vec3 baseCol = primaryColor.rgb;
  float hue = hueShift + f * 0.5 + TIME * speed * 0.05;
  vec3 col = hsv2rgb(vec3(hue, 0.95, 1.0));
  col = mix(col, baseCol, sin(f * 3.14159) * 0.5 + 0.5);
  
  // Add luminous highlights and dark contrast
  float highlight = pow(clamp(f * 1.5 + 0.5, 0.0, 1.0), 3.0) * glowIntensity;
  col += vec3(highlight) * colorSeparation;
  col *= smoothstep(0.1, 0.9, f + 0.3);
  
  // Vignette & dark space depth
  col *= smoothstep(1.8, 0.2, r);
  col = clamp(col, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}
