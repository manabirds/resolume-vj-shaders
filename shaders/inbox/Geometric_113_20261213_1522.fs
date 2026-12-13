/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.8,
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
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float k = 6.2831853 / complexity;
  a = mod(a, k) - k * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float pattern = sin(p.x * 10.0 + tCircle.x * 4.0) * cos(p.y * 10.0 + tCircle.y * 4.0);
  float mandala = smoothstep(0.1, 0.2, abs(pattern));
  
  float tunnel = fract(r * 5.0 - tCircle.x * 2.0);
  float ring = smoothstep(0.0, 0.1, tunnel) * smoothstep(0.2, 0.1, tunnel);
  
  vec3 col = vec3(0.0);
  vec3 primary = vec3(1.0, 0.3, 0.8) + 0.3 * vec3(sin(hueShift*6.283), cos(hueShift*6.283), 0.5);
  
  col += primary * (1.0 - mandala) * (1.0 / (r + 0.2));
  col += vec3(0.1, 0.9, 1.0) * ring * (1.0 - r);
  col *= glowIntensity * (1.0 + audioBass * 0.5);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
