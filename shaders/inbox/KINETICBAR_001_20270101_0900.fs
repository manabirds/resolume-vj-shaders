/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Motorized dual-pivot stage light battens suspended along upper proscenium flanks pitch through phased sine ripples, casting crisp end-cap strobes across an open pitch-black center.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 12.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.3,
      "MAX": 1.4
    },
    {
      "NAME": "uStrobe",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);
  
  if (p.x < 0.28 && abs(p.y) < 0.28) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float t = mod(TIME * uSpeed, 8.0);
  float audioFlash = shapeAudio(uAudioHigh) * uStrobe;
  
  vec3 col = vec3(0.0);
  int maxBars = 12;
  
  for (int i = 0; i < 12; i++) {
    if (float(i) >= uBarCount) continue;
    float fi = float(i);
    float yPos = (fi - 6.0) * 0.08 * uSpread;
    float tilt = 0.2 * sin(t + fi * 0.5);
    
    vec2 barP = p - vec2(0.4, yPos);
    float rotX = barP.x * cos(tilt) - barP.y * sin(tilt);
    float rotY = barP.x * sin(tilt) + barP.y * cos(tilt);
    
    float segDist = length(vec2(rotX - clamp(rotX, -0.3, 0.3), rotY));
    float barIntensity = smoothstep(0.015, 0.002, segDist);
    
    float strobeDuty = step(0.7, fract(t * 2.0 + fi * 0.15)) * audioFlash;
    vec3 barColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.6, 0.1), fi / 12.0);
    
    col += (barColor + vec3(strobeDuty * 2.0)) * barIntensity * 1.2;
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, luma);
  
  gl_FragColor = vec4(col, alpha);
}
