/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A celestial astrolabe compass featuring tilted elliptical orbital rings rotates around a central axis, framing a clear negative space for graphics.",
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
  float r = length(uv) * uScale;
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  
  float ring1 = abs(r - 0.35);
  float ring2 = abs(r - 0.5);
  float ticks = step(0.85, abs(sin(theta * uTicks))) * smoothstep(0.48, 0.5, r) * smoothstep(0.52, 0.5, r);
  
  float ca = cos(t), sa = sin(t);
  vec2 uvTilt = uv * mat2(ca, -sa * uTilt, sa * uTilt, ca);
  float rTilt = length(uvTilt) * uScale;
  float ringTilt = abs(rTilt - 0.42);
  
  col += vec3(1.0, 0.8, 0.2) * (smoothstep(0.01, 0.0, ring1) + ticks) * (1.0 + audio * 1.5);
  col += vec3(0.0, 0.8, 1.0) * smoothstep(0.01, 0.0, ring2);
  col += vec3(0.9, 0.9, 1.0) * smoothstep(0.01, 0.0, ringTilt);
  
  col *= smoothstep(0.15, 0.25, r);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
