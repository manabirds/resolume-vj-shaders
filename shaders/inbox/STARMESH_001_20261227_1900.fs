/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intricate symmetrical sacred-geometry star polygon wireframe lattice frames a clean pitch-black center logo safe zone.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uVertices",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 6.0,
      "MAX": 16.0
    },
    {
      "NAME": "uChordStep",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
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
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  // Logo safe zone guard
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float segmentAngle = 6.2831853 / uVertices;
  float a = mod(theta + t, segmentAngle) - segmentAngle * 0.5;
  float polygonEdge = abs(a) * r;
  
  float line = smoothstep(0.03, 0.005, polygonEdge) * smoothstep(uCenterGap, uCenterGap + 0.1, r);
  line *= (1.0 + bass * 2.0);
  
  vec3 col = vec3(0.0, 0.7, 1.0) * line * uGlow;
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
