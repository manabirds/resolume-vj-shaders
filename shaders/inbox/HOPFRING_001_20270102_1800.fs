/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A stereographic projection of 4D Hopf fibration linked great circles forms a floating torus halo.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.6
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.88,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float r = length(uv);
  float ring = abs(r - 0.6);
  float ringMask = smoothstep(0.08, 0.0, ring);
  
  float safeZone = smoothstep(uCenterGap, uCenterGap + 0.05, r);
  
  vec3 col = vec3(0.8, 0.2, 1.0) * ringMask * uGlow * safeZone;
  col += vec3(0.2, 0.9, 1.0) * smoothstep(0.12, 0.0, ring) * 0.5;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
