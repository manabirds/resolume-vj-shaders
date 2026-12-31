/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A complex 3D parametric torus knot neon tube twists through space with glowing self-illuminating edges against an empty black void.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uKnotP",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uKnotQ",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 9.0
    },
    {
      "NAME": "uTubeRadius",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.4,
      "MAX": 1.6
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float minDist = 10.0;
  
  const int SEGMENTS = 35;
  for(int i = 0; i < SEGMENTS; i++) {
    float phi = float(i) * 6.2831853 / float(SEGMENTS);
    float r = 0.5 + 0.1 * cos(uKnotQ * phi + t);
    float x = r * cos(uKnotP * phi);
    float y = r * sin(uKnotP * phi);
    float z = 0.2 * sin(uKnotQ * phi);
    
    // Rotate 3D
    float c = cos(t * 0.5), s = sin(t * 0.5);
    float x2 = x * c - z * s;
    float z2 = x * s + z * c;
    
    vec2 knot2D = vec2(x2, y) * uScale;
    float d = length(uv - knot2D);
    minDist = min(minDist, d);
  }
  
  float tube = smoothstep(uTubeRadius + 0.01, uTubeRadius, minDist);
  float audioBoost = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  
  vec3 neonGold = vec3(1.0, 0.7, 0.2);
  vec3 neonCyan = vec3(0.1, 0.9, 1.0);
  col = mix(neonCyan, neonGold, 0.5 + 0.5 * sin(t)) * tube * (1.2 + audioBoost * 2.0);
  
  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
