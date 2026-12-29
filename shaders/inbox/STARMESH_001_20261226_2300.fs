/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Complex sacred-geometry star polygon wireframes frame a pristine center safe zone with interlocking metallic struts.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uVertices",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapeAudio(audioBass + uAudioLow);
  
  float angStep = 6.2831853 / uVertices;
  float aMod = mod(th + t, angStep) - angStep * 0.5;
  float d = abs(r * cos(aMod)) - uCenterGap;
  
  float line = smoothstep(0.015, 0.0, abs(d)) * uGlow;
  vec3 col = vec3(0.1, 0.9, 1.0) * line * (1.0 + bass * 2.0);
  
  float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.02, r);
  col *= centerMask;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col = (1.0 - exp(-col * 1.3));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
