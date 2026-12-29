/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A massive EDM festival mainstage aesthetic features thick volumetric neon arches and symmetric laser frames thrusting toward the viewer over a pitch-black abyss.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uTunnelScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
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
      "NAME": "uAudioMed",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float med = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uTunnelScale;
  float r = length(p);
  float angle = atan(p.y, p.x);
  
  float z = fract(1.0 / (r + 0.01) - t * 0.5);
  
  vec3 col = vec3(0.0);
  float gate = smoothstep(0.4, 0.45, abs(p.x)) * smoothstep(0.4, 0.45, abs(p.y));
  
  col += vec3(1.0, 0.0, 0.8) * (1.0 - gate) * (z + med * 0.5) * uGlow;
  col += vec3(0.0, 0.9, 1.0) * (sin(angle * 6.0 + t * 2.0) * 0.5 + 0.5) * smoothstep(0.8, 0.2, r);
  
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
