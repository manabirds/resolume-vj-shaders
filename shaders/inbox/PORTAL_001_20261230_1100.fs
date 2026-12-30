/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A razor-thin heptagonal mirror shaft tunnels backward into pure obsidian void, stepping progressively smaller polygon rings along a slow helical bank with crisp specular corner highlights.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 7.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

// Regular polygon SDF
float sdPolygon(vec2 p, float n, float r) {
  float a = atan(p.x, p.y) + 3.14159265;
  float b = 6.2831853 / n;
  return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = shapeAudio(uAudioLow);
  float cycle = mod(TIME * uSpeed, 8.0) / 8.0;
  
  vec3 col = vec3(0.0);
  const int NUM_FRAMES = 12;
  
  for (int i = 0; i < NUM_FRAMES; i++) {
    float fi = float(i) / float(NUM_FRAMES);
    float zProg = fract(fi - cycle);
    
    // Exponential corridor scale
    float scale = exp(-zProg * 3.5) * (1.0 + kick * 0.15);
    float twistAngle = (1.0 - zProg) * uTwist * 6.2831853 + sin(cycle * 6.2831853) * 0.2;
    
    mat2 rot = mat2(cos(twistAngle), -sin(twistAngle), sin(twistAngle), cos(twistAngle));
    vec2 pRot = rot * uv;
    
    float dPoly = abs(sdPolygon(pRot, uSides, scale * 0.55));
    float lineW = uFrameWidth * scale;
    float fw = max(fwidth(dPoly), 0.0008);
    
    // Sharp neon wireframe with high-power specular core
    float wire = smoothstep(lineW + fw, lineW - fw, dPoly);
    float glow = exp(-dPoly * 45.0 / max(scale, 0.05));
    
    // Distance attenuation
    float fade = smoothstep(0.0, 0.25, zProg) * smoothstep(1.0, 0.7, zProg);
    
    // Frame chromatic color: Cool white core with cyan & violet wings
    vec3 frameCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.2, 1.0), zProg);
    frameCol = mix(frameCol, vec3(1.0), wire);
    
    // Corner glint highlight
    float cornerGlint = pow(max(cos(atan(pRot.y, pRot.x) * uSides), 0.0), 16.0);
    
    col += (frameCol * wire * 1.5 + glow * frameCol * 0.8 + cornerGlint * 0.5 * vec3(1.0)) * fade;
  }
  
  // Tonemapping to prevent whiteout
  col = col / (col + vec3(1.0));
  
  // Black floor cut & Alpha output
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
