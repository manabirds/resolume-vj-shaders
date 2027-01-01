/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing magnetic field curves arc fluidly between two invisible electrostatic attractors across a void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  vec2 p1 = vec2(-uPoleDist, 0.0);
  vec2 p2 = vec2(uPoleDist, 0.0);
  
  float d1 = length(uv - p1);
  float d2 = length(uv - p2);
  float potential = log(d1 / max(d2, 0.001)) * uFieldDensity;
  
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float wave = sin(potential - t * uPulseRate + audioKick * 3.0);
  float line = smoothstep(0.8, 1.0, abs(wave));
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.8, 1.0) * line * uGlow;
  col += vec3(0.8, 0.1, 0.9) * (1.0 - clamp(d1 * d2 * 4.0, 0.0, 1.0));
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
