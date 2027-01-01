/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fine optical grating lines split white illumination into razor-sharp iridescent red, green, and blue interference bands.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 20.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float grating = sin(uv.x * uSlits * 6.283 + t) * cos(uv.y * uSlits * 6.283);
  float pattern = pow(abs(grating), uBeamSharpness) * (1.0 + audioKick * 2.0);
  
  vec3 col = vec3(0.0);
  col.r += pattern * (0.5 + 0.5 * sin(uv.x * uDispersion + t));
  col.g += pattern * (0.5 + 0.5 * sin(uv.x * uDispersion + t + 2.094));
  col.b += pattern * (0.5 + 0.5 * sin(uv.x * uDispersion + t + 4.188));
  
  col *= uGlow;
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
