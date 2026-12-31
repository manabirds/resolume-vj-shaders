/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp laser scan beams sweep back and forth across the dark field, leaving behind stretched volumetric light trails.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uBeamCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 1.0,
      "MAX": 16.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uSharpness",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= uBeamCount) break;
    float fi = float(i);
    float angle = fi * 0.523598 + sin(t * 0.5 + fi) * uSpread;
    vec2 dir = vec2(cos(angle), sin(angle));
    float dist = abs(dot(uv, dir)) * (0.8 + fi * 0.1);
    float sweep = sin(t * 2.0 + fi * 1.5);
    float beam = exp(-dist * uSharpness) * max(0.0, cos(t * 1.2 + fi));
    
    vec3 c = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.7), fract(fi * 0.35));
    col += c * beam * (1.0 + bass * 2.0);
  }
  
  col = col / (1.0 + col);
  float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, l);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
