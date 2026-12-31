/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Thick volumetric neon festival light gates recede into a deep perspective vanishing point while synchronized laser ribbons sweep across the sides.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gateWidth",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.3,
      "MAX": 1.2
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0;
  float zWarp = fract(-t * 2.0 + (1.0 / (abs(uv.y) + 0.1)) * 0.1);
  
  vec3 col = vec3(0.0);
  float d = abs(uv.x) - gateWidth * (1.0 / (abs(uv.y) + 0.2));
  float gateMask = smoothstep(0.02, 0.0, abs(d) - 0.01) * smoothstep(-0.5, 0.2, uv.y);
  
  float corridorZ = fract(zWarp + audioBass * 0.2);
  vec3 neonPink = vec3(1.0, 0.1, 0.6);
  vec3 neonCyan = vec3(0.0, 0.9, 1.0);
  
  col += gateMask * mix(neonPink, neonCyan, corridorZ) * (1.5 + audioMed * 2.0);
  
  // Laser sweep
  float laserX = uv.x - sin(t * 6.2831853 + uv.y * 3.0) * 0.4;
  float laser = smoothstep(0.008, 0.0, abs(laserX)) * (0.5 + 0.5 * sin(t * 12.0));
  col += laser * neonCyan * (1.0 + audioHigh * 1.5);
  
  col = acesApprox(col * glow);
  gl_FragColor = vec4(col, 1.0);
}
