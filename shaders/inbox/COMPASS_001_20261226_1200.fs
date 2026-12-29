/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A celestial astrolabe compass featuring tilted elliptical orbital rings rotates around a pitch-black center safe zone, evoking ancient navigational instruments.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uTicks",
      "TYPE": "float",
      "DEFAULT": 72.0,
      "MIN": 24.0,
      "MAX": 144.0
    },
    {
      "NAME": "uTilt",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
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
  uv *= uScale;
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  // Center Safe Zone & Outer Rings
  float ring1 = abs(r - 0.35);
  float ring2 = abs(r - 0.55);
  float ringMask = smoothstep(0.005, 0.0, min(ring1, ring2));
  col += vec3(1.0, 0.8, 0.3) * ringMask * (1.0 + audioBoost * 2.0);
  
  // Tilted Orbits (4-layer fixed loop)
  for (int i = 0; i < 4; i++) {
    float fi = float(i) + 1.0;
    float angle = t * (fi * 0.5) + fi * 1.57;
    vec2 rotUV = vec2(uv.x * cos(angle) - uv.y * sin(angle), uv.x * sin(angle) + uv.y * cos(angle));
    rotUV.y /= max(uTilt * fi * 0.4, 0.1);
    float orbitR = length(rotUV);
    float orbitLine = abs(orbitR - (0.2 + fi * 0.08));
    float orbitMask = smoothstep(0.004, 0.0, orbitLine);
    col += vec3(0.0, 0.9, 1.0) * orbitMask * 0.8;
  }
  
  // Center safe zone cutout
  float centerSafe = smoothstep(0.18, 0.22, r);
  col *= centerSafe;
  
  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = 1.0;
  if (uAlphaMode) {
    col *= smoothstep(0.02, 0.08, lum);
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
