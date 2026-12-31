/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested Platonic solids feature an outer icosahedron and a counter-rotating inner octahedron rendered analytically with glowing edge projections.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.2,
      "MAX": 1.2
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.005,
      "MAX": 0.05
    },
    {
      "NAME": "uVertexFlare",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioLow",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float audioBoost = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv / uScale;
  float cs = cos(t), sn = sin(t);
  mat2 rot = mat2(cs, -sn, sn, cs);
  p = rot * p;
  
  float d1 = abs(length(p) - 0.45) - 0.01;
  float d2 = abs(length(p) - 0.25) - 0.01;
  
  float innerHex = abs(p.x * 0.866 + p.y * 0.5) + abs(p.y) - 0.35;
  
  float edge1 = smoothstep(uGlow, 0.0, abs(d1));
  float edge2 = smoothstep(uGlow, 0.0, abs(innerHex));
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.9, 1.0) * edge1 * (1.0 + audioBoost);
  col += vec3(0.8, 0.2, 1.0) * edge2 * (1.2 + audioBoost * 1.5);
  
  float flare = uVertexFlare * (0.5 + 0.5 * sin(t * 4.0)) / (length(p) + 0.05);
  col += vec3(1.0, 1.0, 1.0) * clamp(flare * 0.02, 0.0, 1.0);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
