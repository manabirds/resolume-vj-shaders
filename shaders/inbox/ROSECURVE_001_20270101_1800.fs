/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A multi-petaled polar rose curve blooms and rotates continuously to form an intricate glowing lotus mandala.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.78539816;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float bass = shapeAudio(uAudioLow);
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < 5; i++) {
    if (float(i) >= uLayers) break;
    float rot = t * (mod(float(i), 2.0) == 0.0 ? 0.5 : -0.5);
    float roseR = 0.4 * abs(cos(uPetals * (theta + rot))) + bass * 0.1;
    float d = abs(r - roseR);
    float glow = uGlow / (d + 0.005);
    vec3 layerCol = 0.5 + 0.5 * cos(float(i) * 1.2 + vec3(0.0, 2.0, 4.0) + t);
    col += layerCol * glow;
  }
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
