/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel sawtooth lens rings encircle a strictly pitch-black central aperture, catching rotating virtual beams with razor-sharp specular prism flashes and delicate spectral edge dispersion.",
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
  float t = mod(TIME * uSweepSpeed, 8.0) / 8.0 * 6.2831853;
  
  float r = length(uv);
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float theta = atan(uv.y, uv.x);
  float ringVal = fract(r * uRingDensity - t * 0.5);
  float sawtooth = abs(ringVal - 0.5) * 2.0;
  
  float sweep = max(0.0, cos(theta - t));
  
  vec3 col = vec3(0.2, 0.7, 1.0) * pow(sawtooth, 4.0) * (0.5 + 1.5 * sweep);
  col += vec3(0.8, 0.4, 1.0) * (1.0 - sawtooth) * sweep * uDispersion;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
