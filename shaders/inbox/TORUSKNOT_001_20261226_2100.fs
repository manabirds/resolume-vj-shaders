/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A complex 3D parametric torus knot tube loops through space with glowing neon surface highlights, tumbling gracefully against an absolute black void.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  float minDist = 10.0;
  vec3 knotPos = vec3(0.0);
  
  for (int i = 0; i < 40; i++) {
    float phi = float(i) * 0.1570796;
    float r0 = 0.35 + 0.15 * cos(uKnotQ * phi);
    vec3 p3 = vec3(
      r0 * cos(uKnotP * phi),
      r0 * sin(uKnotP * phi),
      0.25 * sin(uKnotQ * phi)
    );
    
    float ca = cos(t), sa = sin(t);
    p3.xz = mat2(ca, -sa, sa, ca) * p3.xz;
    p3.xy = mat2(cos(t * 0.7), -sin(t * 0.7), sin(t * 0.7), cos(t * 0.7)) * p3.xy;
    p3 *= uScale;
    
    vec2 p2 = p3.xy;
    float d = length(uv - p2) - uTubeRadius;
    if (d < minDist) {
      minDist = d;
      knotPos = p3;
    }
  }
  
  float intensity = smoothstep(0.03, 0.0, minDist);
  intensity *= (1.0 / (1.0 + abs(knotPos.z) * 1.5)) * (1.0 + audio * 1.5);
  
  vec3 col = vec3(0.0);
  vec3 cNeon = vec3(0.0, 0.9, 1.0);
  vec3 cViolet = vec3(0.8, 0.2, 1.0);
  col += mix(cViolet, cNeon, clamp(knotPos.z + 0.5, 0.0, 1.0)) * intensity;
  col += vec3(1.0) * pow(intensity, 3.0);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
