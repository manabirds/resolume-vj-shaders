/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Massive volumetric neon arch-gates and thick sweeping light-trail ribbons rush toward the viewer along a deep mainstage EDM festival vanishing runway over pitch black. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uGateDensity",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;
  float beat = 0.5 + 0.5 * cos(phase * 6.2831853);
  float audioBoost = shapeAudio(audioBass) * 0.8;

  vec3 col = vec3(0.0);
  float z = 1.0 / (abs(uv.y) + 0.05);
  float x = uv.x * z;
  
  float tunnelPos = x * x + uv.y * uv.y;
  float gate = sin(z * uGateDensity - TIME * speed * 3.0 + t);
  float gateEdge = smoothstep(0.8, 0.95, abs(gate));
  
  vec3 neonPink = vec3(1.0, 0.05, 0.5);
  vec3 neonCyan = vec3(0.05, 0.9, 1.0);
  vec3 neonPurple = vec3(0.6, 0.1, 1.0);
  
  float mask = smoothstep(0.0, 0.2, abs(uv.x) - 0.02) * smoothstep(0.0, 0.2, abs(uv.y) - 0.02);
  vec3 baseColor = mix(neonCyan, neonPink, sin(z * 0.2 + TIME) * 0.5 + 0.5);
  
  float glow = gateEdge * uGlow * (1.0 + audioBoost * 2.0) / (abs(gate + 0.1) + 0.05);
  col += baseColor * glow * (0.5 + 0.5 * beat);
  
  float ribbon = sin(uv.x * 10.0 + TIME * 4.0) * cos(uv.y * 10.0 - TIME * 3.0);
  col += neonPurple * smoothstep(0.85, 0.98, abs(ribbon)) * 0.7 * uGlow;

  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
