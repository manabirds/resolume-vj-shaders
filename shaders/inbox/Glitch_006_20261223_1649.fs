/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Bold dynamic RGB chromatic split waves and cyber data-streams.",
  "CREDIT": "VJ Artist",
  "CATEGORIES": ["Glitch"],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioHigh",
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
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(17.1, 311.7))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float slice = floor(uv.y * 20.0 + tLoop * 5.0);
  float glitchOffset = (hash(vec2(slice, tLoop)) - 0.5) * 0.1 * uIntensity * (1.0 + audioBoost);
  
  vec2 uvR = uv + vec2(glitchOffset + 0.01, 0.0);
  vec2 uvG = uv + vec2(glitchOffset, 0.0);
  vec2 uvB = uv + vec2(glitchOffset - 0.01, 0.0);
  
  float streamR = step(0.95, fract(uvR.y * 10.0 + tLoop * 2.0)) * step(abs(uvR.x), 0.6);
  float streamG = step(0.95, fract(uvG.y * 10.0 + tLoop * 2.0)) * step(abs(uvG.x), 0.6);
  float streamB = step(0.95, fract(uvB.y * 10.0 + tLoop * 2.0)) * step(abs(uvB.x), 0.6);
  
  vec3 col = vec3(streamR, streamG, streamB) * uIntensity;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
