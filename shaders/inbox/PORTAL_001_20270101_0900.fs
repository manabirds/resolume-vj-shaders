/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Recursively scaled chamfered polygonal baffles plunge inward with progressive corkscrew twist, framing a deep spotless void while keeping outer perimeter energy crisp for overlay blending.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSides",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": -1.5,
      "MAX": 1.5
    },
    {
      "NAME": "uFrameWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uAudioLow",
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

float polySdf(vec2 p, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float b = 6.2831853 / n;
  return cos(floor(0.5 + a / b) * b - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  if (length(uv) < 0.3) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float t = mod(TIME * uSpeed, 8.0);
  float audioZoom = shapeAudio(uAudioLow) * 0.1;
  
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float scale = exp(-fract(fi / 12.0 - t * 0.1) * 3.0 + audioZoom);
    float ang = fi * uTwist + t * 0.2;
    
    vec2 rotUv = vec2(
      uv.x * cos(ang) - uv.y * sin(ang),
      uv.x * sin(ang) + uv.y * cos(ang)
    ) * scale;
    
    float d = abs(polySdf(rotUv, uSides) - 0.4);
    float line = smoothstep(uFrameWidth, 0.0, d);
    
    vec3 frameCol = mix(vec3(0.1, 0.6, 1.0), vec3(0.8, 0.2, 1.0), fi / 12.0);
    col += frameCol * line * scale;
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, luma);
  
  gl_FragColor = vec4(col, alpha);
}
