/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0);
  float zOffset = t * 1.5;
  
  vec2 p = uv;
  float r = length(p);
  float a = atan(p.y, p.x);
  
  vec3 col = vec3(0.0);
  
  for (float i = 0.0; i < 6.0; i++) {
    float z = mod(i * 0.8 - zOffset, 4.8);
    float intensity = 1.0 / (z + 0.2);
    
    float sides = 6.0;
    float d = cos(floor(0.5 + a * sides / 6.28318) * 6.28318 / sides - a) * r;
    
    float gate = abs(d - 0.5 * intensity);
    float bloom = smoothstep(0.08 * intensity, 0.0, gate);
    
    vec3 neonColor = mix(
      vec3(0.0, 0.9, 1.0),
      vec3(1.0, 0.0, 0.6),
      sin(i + t * 0.5) * 0.5 + 0.5
    );
    
    col += neonColor * bloom * intensity * uGlow;
  }
  
  col += vec3(0.1, 0.0, 0.3) * (0.5 / (r + 0.1));
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
