/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Stepped lighthouse lens rings refract light through sharp sawtooth profile gradients around a dark core. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.42,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uRingDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 28.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uSweepSpeed",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 2.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float loopProgress = mod(TIME * uSweepSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float ringVal = fract((r - uCenterGap) * uRingDensity - t * 0.2);
  float sawtooth = abs(ringVal - 0.5) * 2.0;
  float rim = smoothstep(0.85, 0.98, sawtooth);
  
  float sweep = sin(theta * 3.0 + t + tCircle.x) * 0.5 + 0.5;
  
  vec3 col = vec3(0.0);
  vec3 baseColor = vec3(0.2, 0.8, 1.0);
  vec3 dispColor = vec3(1.0, 0.4, 0.8);
  
  col += baseColor * rim * (0.8 + sweep * 0.5);
  col += dispColor * rim * uDispersion * sweep;
  
  col = col / (1.0 + col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, lum);
  
  gl_FragColor = vec4(col, alpha);
}
