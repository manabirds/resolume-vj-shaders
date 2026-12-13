/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "gridDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 p = uv * gridDensity;
  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  
  float wave = sin(id.x * 0.5 + tCircle.x * 3.0) + cos(id.y * 0.5 + tCircle.y * 3.0);
  float h = wave * 0.3 + 0.5;
  
  float box = max(abs(f.x), abs(f.y));
  float edge = smoothstep(0.4, 0.48, box);
  
  vec3 col = vec3(0.0);
  if (box < 0.45) {
    vec3 baseCol = vec3(0.05, 0.1, 0.2) + 0.3 * vec3(sin(hueShift * 6.283 + id.x * 0.2), cos(hueShift * 6.283 + id.y * 0.2), 0.8);
    col = baseCol * (h * 0.8 + 0.2);
  }
  
  if (edge > 0.0) {
    vec3 neon = vec3(0.0, 1.0, 0.9) * (1.0 + audioBass * 1.5);
    col = mix(col, neon, edge * glowIntensity);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
