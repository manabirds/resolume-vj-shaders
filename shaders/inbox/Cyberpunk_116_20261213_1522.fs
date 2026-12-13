/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "tunnelDepth",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.7,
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
  
  float gateZ = fract(1.0 / (r + 0.05) - tCircle.x * 2.0);
  float gate = smoothstep(0.1, 0.2, gateZ) * smoothstep(0.3, 0.2, gateZ);
  
  float rays = abs(sin(a * 6.0 + tCircle.y * 3.0));
  
  vec3 col = vec3(0.0);
  vec3 neonCyan = vec3(0.0, 0.9, 1.0);
  vec3 neonMagenta = vec3(1.0, 0.0, 0.8);
  
  col += mix(neonCyan, neonMagenta, sin(a + t) * 0.5 + 0.5) * gate * (1.0 + audioBass * 2.0);
  col += neonCyan * rays * smoothstep(0.5, 0.0, r) * 0.5;
  col *= glowIntensity;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
