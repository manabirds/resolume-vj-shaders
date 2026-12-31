/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Energetic horizontal raster slices snap violently sideways across bright neon data bands, tearing apart into bold RGB chromatic offsets mimicking sudden broadcast sync loss.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uGlitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float slice = floor(uv.y * 20.0 + t * 5.0);
  float offset = (fract(sin(slice) * 43758.5453) - 0.5) * uGlitchIntensity * (1.0 + audioBoost);
  
  vec2 uvR = uv + vec2(offset + 0.01, 0.0);
  vec2 uvG = uv + vec2(offset, 0.0);
  vec2 uvB = uv + vec2(offset - 0.01, 0.0);
  
  float patR = step(0.8, sin(uvR.x * 10.0 + t * 10.0));
  float patG = step(0.8, sin(uvG.x * 10.0 + t * 10.0));
  float patB = step(0.8, sin(uvB.x * 10.0 + t * 10.0));
  
  vec3 col = vec3(patR, patG, patB);
  col *= smoothstep(0.4, 0.0, abs(uv.y));
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
