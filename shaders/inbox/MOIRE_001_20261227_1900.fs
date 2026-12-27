/*{
  "ISFVSN": "2.0",
  "TYPE": "FMT_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar concentric circular waves intersect with a rotating parallel line grid to create a high-contrast laser Moire interference pattern.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 28.0,
      "MIN": 5.0,
      "MAX": 80.0
    },
    {
      "NAME": "uSharpness",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "uAudioFFT",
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
  
  float r = length(uv);
  float audioBoost = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
  
  float wave1 = sin(r * uDensity - t * 3.0);
  
  float c = cos(t * 0.5);
  float s = sin(t * 0.5);
  mat2 rot = mat2(c, -s, s, c);
  vec2 rotUV = rot * uv;
  float wave2 = sin(rotUV.x * uDensity + audioBoost * 4.0);
  
  float moire = abs(wave1 + wave2);
  float linePattern = exp(-moire * uSharpness);
  
  vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.6), 0.5 + 0.5 * sin(r * 5.0 - t));
  col *= linePattern * (1.0 + audioBoost);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
