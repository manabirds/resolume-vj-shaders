/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous pendulum orbs hang on taut hairline cords from unseen top pivots, tracing cascading polyrhythmic waves against open blackness before drifting back into brief synchronized alignment.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uOrbCount",
      "TYPE": "float",
      "DEFAULT": 14.0,
      "MIN": 6.0,
      "MAX": 20.0
    },
    {
      "NAME": "uDetune",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.6
    },
    {
      "NAME": "uOrbSize",
      "TYPE": "float",
      "DEFAULT": 0.022,
      "MIN": 0.008,
      "MAX": 0.05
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec3 col = vec3(0.0);
  vec2 pivot = vec2(0.0, 0.75);
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 20; i++) {
    if (float(i) >= uOrbCount) continue;
    float fi = float(i);
    float freq = 1.0 + fi * uDetune;
    float angle = 0.55 * sin(t * freq + fi * 0.3) * (1.0 + audioMod * 0.2);
    float lengthArm = 0.85 - fi * 0.025;
    
    vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * lengthArm;
    
    vec2 pa = uv - pivot;
    vec2 ba = orbPos - pivot;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    float dLine = length(pa - ba * h);
    float lineGlow = 0.002 / max(dLine, 0.0005);
    
    float dOrb = length(uv - orbPos);
    float orbGlow = uOrbSize / max(dOrb, 0.001);
    
    vec3 orbCol = vec3(
      sin(fi * 0.5) * 0.5 + 0.5,
      cos(fi * 0.3) * 0.5 + 0.5,
      1.0
    );
    
    col += orbCol * (lineGlow * 0.3 + orbGlow * 0.6);
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
