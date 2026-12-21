/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "gateDensity",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0.5,
      "MAX": 2
    },
    {
      "NAME": "bloom",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0);
  float audioKick = pow(clamp(audioBass, 0.0, 1.0), 2.5);
  
  uv = abs(uv);
  float z = 0.3 / max(length(uv), 0.01);
  float pZ = mod(z + t * 2.0, 1.0 / gateDensity);
  
  vec2 p = uv * z;
  float gateD = max(abs(p.x) - 1.0, abs(p.y) - 1.0);
  float lineD = abs(gateD);
  
  float gateRing = smoothstep(0.08, 0.0, abs(pZ - 0.5 * (1.0 / gateDensity)));
  float lineGlow = 0.01 / (lineD + 0.01);
  
  vec3 cyan = vec3(0.0, 1.0, 0.9);
  vec3 magenta = vec3(1.0, 0.0, 0.6);
  vec3 color = mix(cyan, magenta, sin(z * 0.2 + hueShift * 6.28) * 0.5 + 0.5);
  
  vec3 finalCol = color * lineGlow * gateRing * (bloom + audioKick);
  finalCol += mix(cyan, magenta, 0.5) * exp(-length(uv) * 4.0) * (0.5 + audioKick);
  
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
