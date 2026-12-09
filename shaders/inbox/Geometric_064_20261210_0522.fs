/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float t = TIME * speed + phase * 2.0;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  a += twist * sin(r * 2.0 - t);
  float n = density;
  float sector = 6.2831853 / n;
  a = mod(a, sector) - sector * 0.5;
  
  vec2 st = vec2(cos(a), sin(a)) * r;
  
  float d = 0.0;
  vec3 col = vec3(0.0);
  
  for (int i = 1; i < 5; i++) {
    float fi = float(i);
    float z = fract(t * 0.2 + fi * 0.25);
    float size = mix(3.0, 0.1, z);
    float innerD = abs(length(st - vec2(0.0, 0.0)) - size);
    float intensity = smoothstep(0.08, 0.0, innerD) / (z * 2.0 + 0.2);
    vec3 baseCol = hsv2rgb(vec3(hueShift + fi * 0.15 + z * 0.2, 0.8, 1.0));
    col += baseCol * intensity * (1.0 + audioBass * 1.5);
  }
  
  float centerGlow = 0.1 / (r + 0.05);
  col += primaryColor.rgb * centerGlow * (0.5 + audioMed * 1.0);
  
  col *= glow;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}