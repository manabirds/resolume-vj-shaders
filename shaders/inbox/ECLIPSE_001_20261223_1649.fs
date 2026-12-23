/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Black Hole Eclipse Accretion Corona Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = shapeAudio(uAudioLow);
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  // Swirl distortion with gravitational pull
  float swirlTheta = theta + uSwirl / max(r, 0.04) - tLoop * 2.0;
  
  // Polar plasma noise filaments
  float filaments = sin(swirlTheta * 6.0 + sin(swirlTheta * 3.0 + r * 15.0));
  filaments += 0.5 * sin(swirlTheta * 12.0 - r * 25.0);
  filaments = abs(filaments) * 0.6;
  
  // Corona exponential brightness with event horizon occlusion
  float currentRadius = uRadius * (1.0 + kick * 0.12);
  float horizonMask = smoothstep(currentRadius, currentRadius + 0.025, r);
  float coronaFalloff = exp(-abs(r - currentRadius) * (uCorona - kick * 2.5));
  
  float photonRing = 0.003 / (abs(r - currentRadius) + 0.003);
  
  vec3 plasmaCol = mix(vec3(1.0, 0.6, 0.1), vec3(0.2, 0.9, 1.0), sin(swirlTheta * 2.0) * 0.5 + 0.5);
  vec3 col = horizonMask * (coronaFalloff * (0.8 + filaments) * plasmaCol + photonRing * vec3(1.0, 0.95, 0.85));
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
