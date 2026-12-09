/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float t = TIME * speed * 0.2 + phase * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float d = density;
  float angleStep = 6.2831853 / d;
  a = mod(a, angleStep) - angleStep * 0.5;
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float pattern = 0.0;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    p *= mat2(cos(t * 0.1 * fi), -sin(t * 0.1 * fi), sin(t * 0.1 * fi), cos(t * 0.1 * fi));
    p += vec2(sin(t * 0.2), cos(t * 0.3)) * 0.2;
    pattern += sin(p.x * fi + t) * cos(p.y * fi - t);
  }
  
  float audioBoost = 1.0 + audioBass * 0.8;
  float lineDist = abs(sin(pattern * 3.14159) / (3.0 * fi));
  
  float intensity = smoothstep(0.4, 0.0, abs(r - 0.5 * audioBoost)) * 0.5;
  intensity += 0.1 / (abs(pattern) + 0.05);
  intensity *= glowIntensity;
  
  vec3 baseCol = primaryColor.rgb;
  vec3 col = baseCol * intensity;
  
  float hue = fract(hueShift + r * 0.2 + t * 0.05);
  col = mix(col, hsv2rgb(vec3(hue, 0.8, 1.0)) * intensity, 0.5);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}