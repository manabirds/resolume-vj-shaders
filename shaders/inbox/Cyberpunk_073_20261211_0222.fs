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
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    },
    {
      "NAME": "secondaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.1, 0.6, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float t = mod(TIME * speed, 8.0) / 8.0;
  float angle = t * 6.2831853;
  
  // Audio reaction
  float audioBoost = 1.0 + audioBass * 0.4 + audioVolume * 0.2;
  
  vec3 col = vec3(0.0);
  float dTotal = 0.0;
  
  // Tunnel raymarching equivalent via repeating planes
  float zSpeed = t * 6.2831853;
  vec2 p = uv;
  float r = length(p);
  float a = atan(p.y, p.x);
  
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float z = mod(fi * 0.8 - zSpeed + phase * 1.5, 4.8);
    if (z < 0.1) continue;
    
    // Rotate per layer for symmetry
    float rot = a + fi * 1.0471975 + cos(zSpeed * 0.5) * 0.2;
    vec2 q = vec2(cos(rot), sin(rot)) * r;
    
    float hex = sdHexagon(q, 0.2 + z * 0.25);
    float th = 0.015 / (abs(hex) + 0.02);
    
    vec3 layerCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(fi + zSpeed) * 0.5 + 0.5);
    col += layerCol * th * smoothstep(4.8, 0.0, z) * audioBoost;
  }
  
  // Center laser burst & volumetric glow
  float centerGlow = 0.05 / (r + 0.01) * (0.5 + 0.5 * sin(phase * 6.2831853));
  col += primaryColor.rgb * centerGlow * glowIntensity;
  
  // Color grading and hue shift
  if (hueShift > 0.0) {
    vec3 hsv = col;
    // Simple channel rotate for hue
    col = mix(col, col.gbr, hueShift);
  }
  
  col = clamp(col * glowIntensity, 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
