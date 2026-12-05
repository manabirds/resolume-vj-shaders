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
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.5
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    }
  ]
}*/

vec3 hue2rgb(float c) {
  vec3 rgb = clamp(abs(mod(c * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
  return rgb * rgb * (3.0 - 2.0 * rgb);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float t = TIME * speed;
  
  // Twist effect
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * twist * 0.2;
  uv = vec2(cos(a), sin(a)) * r;
  
  vec3 col = vec3(0.0);
  
  // Raymarching-like tunnel effect using polar coordinates
  float d = 0.1 / (r + 0.05);
  float z = fract(d - t * 0.5);
  
  // Hexagonal pattern repetition
  vec2 st = uv * (density / (r + 0.1));
  st = abs(fract(st) - 0.5);
  float c = max(st.x, st.y);
  
  if (r < 0.8 && r > 0.05) {
    float beam = smoothstep(0.4, 0.45, c) * smoothstep(0.5, 0.45, c);
    beam *= smoothstep(0.0, 0.2, z) * smoothstep(1.0, 0.8, z);
    
    vec3 baseCol = mix(vec3(0.0, 1.0, 1.0), vec3(1.0, 0.0, 0.5), sin(t + r * 5.0) * 0.5 + 0.5);
    baseCol = mix(baseCol, hue2rgb(hueShift), 0.5);
    
    col += baseCol * beam * (1.0 / (r * 2.0 + 0.2)) * (1.0 + pulse * sin(t * 10.0));
  }
  
  // Center core glow
  col += vec3(0.2, 0.5, 1.0) * (0.1 / (r + 0.01)) * glowIntensity;
  
  col = clamp(col * glowIntensity, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}