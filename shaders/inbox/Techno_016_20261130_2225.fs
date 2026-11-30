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
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gridSize",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "depth",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  vec3 rayOrigin = vec3(0.0, 0.0, -t);
  vec3 rayDir = normalize(vec3(uv, 1.0));
  
  float accum = 0.0;
  vec3 p = rayOrigin;
  
  for(int i = 0; i < 32; i++) {
    vec3 q = mod(p, gridSize) - 0.5 * gridSize;
    float d = length(max(abs(q) - 0.1, 0.0)) - 0.02;
    p += rayDir * max(d, 0.02);
    accum += 1.0 / (1.0 + abs(d) * 20.0);
  }
  
  float intensity = (accum / 32.0) * glowIntensity;
  intensity = clamp(intensity, 0.0, 1.0);
  
  vec3 col = vec3(intensity) * vec3(0.9, 0.95, 1.0);
  
  // Edge vignette for framing
  col *= smoothstep(1.0, 0.2, length(uv));
  
  float alpha = dot(col, vec3(0.299, 0.587, 0.114));
  gl_FragColor = vec4(col, alpha);
}