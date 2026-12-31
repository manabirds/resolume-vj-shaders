/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails streak outward from a secure central void, creating an immersive sense of high-speed stellar warp travel.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uTrailLength",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.1,
      "MAX": 1.2
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.15,
      "MIN": 0.02,
      "MAX": 0.5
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
  if (r < uSpread) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float id = floor(theta * uDensity * 5.0);
  float rand = fract(sin(id * 12.9898) * 43758.5453);
  float speedMult = 1.0 + rand * 3.0;
  float pos = fract(r - t * speedMult);
  
  float trail = smoothstep(uTrailLength, 0.0, pos) * smoothstep(uSpread, uSpread + 0.1, r);
  vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(0.8, 0.2, 1.0), rand) * trail * (1.0 + bass * 2.0);
  
  col = col / (1.0 + col);
  float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, l);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
