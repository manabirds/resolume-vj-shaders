/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-speed 3D perspective neon tunnel rushing toward camera for EDM festival stage visuals.",
  "CREDIT": "Expert VJ Shader",
  "CATEGORIES": ["Cyberpunk"],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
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
      "NAME": "gateDensity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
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
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0;
  float zPos = loopT * 10.0;

  vec3 col = vec3(0.0);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  if (r > 0.02) {
    float depth = 1.0 / r;
    float tunnelZ = depth + zPos;
    
    float cell = fract(tunnelZ * gateDensity * 0.2);
    float gateDist = abs(cell - 0.5);
    
    float sides = 6.0;
    float poly = cos(floor(0.5 + a * sides / 6.2831853) * 6.2831853 / sides - a) * r;
    
    float lineMask = smoothstep(0.02, 0.0, abs(poly - 0.4) - 0.01);
    float glow = smoothstep(0.15, 0.0, abs(poly - 0.4)) * 0.5;
    
    float longitudinalGlow = smoothstep(0.1, 0.0, gateDist);
    
    vec3 baseCol = palette(tunnelZ * 0.05 + hueShift);
    col = baseCol * (lineMask + glow) * (1.0 + longitudinalGlow * 2.0) * glowIntensity;
  }

  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
